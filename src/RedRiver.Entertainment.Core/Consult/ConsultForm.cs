using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace RedRiver.Entertainment.Core.Consult;

/// <summary>Chuẩn hóa và kiểm tra form tư vấn. Máy chủ luôn gọi, kể cả khi trình duyệt đã kiểm.</summary>
public static partial class ConsultForm
{
    public const int NameLimit = 100;
    public const int LineLimit = 150;
    public const int EmailLimit = 254;
    public const int PhoneLimit = 30;
    public const int MessageMin = 10;
    public const int MessageLimit = 2000;
    public const int SourceLimit = 500;
    public const int GuestsMax = 100000;
    public const int PhoneDigitsMin = 8;
    public const int PhoneDigitsMax = 15;
    public const int DateYears = 5;

    private const string _required = "required";
    private const string _long = "long";
    private const string _short = "short";
    private const string _format = "format";
    private const string _range = "range";

    /// <param name="today">Ngày hôm nay theo giờ Asia/Bangkok, do bên gọi cấp.</param>
    public static ConsultCheck Check(ConsultInput input, DateOnly today)
    {
        Dictionary<string, string> errors = [];
        string name = Line(input.Name);
        string organisation = Line(input.Organisation);
        string email = Line(input.Email);
        string phone = Line(input.Phone);
        string need = Line(input.Need);
        string topic = Line(input.Topic);
        string message = Block(input.Message);

        Require(errors, "name", name, NameLimit);
        Optional(errors, "organisation", organisation, LineLimit);
        Optional(errors, "topic", topic, LineLimit);
        Require(errors, "message", message, MessageLimit);
        if (message.Length is > 0 and < MessageMin)
        {
            errors["message"] = _short;
        }

        if (email.Length == 0 && phone.Length == 0)
        {
            errors["email"] = _required;
            errors["phone"] = _required;
        }

        if (email.Length > 0 && !IsEmail(email))
        {
            errors["email"] = email.Length > EmailLimit ? _long : _format;
        }

        if (phone.Length > 0)
        {
            string? phoneError = PhoneError(phone);
            if (phoneError is not null)
            {
                errors["phone"] = phoneError;
            }
        }

        if (!ConsultNeeds.IsValid(need))
        {
            errors["need"] = need.Length == 0 ? _required : _format;
        }

        DateOnly? date = ParseDate(input.PreferredDate, today, errors);
        int? guests = ParseGuests(input.Guests, errors);

        if (!input.Consent)
        {
            errors["consent"] = _required;
        }

        if (!Guid.TryParse(input.Key, out Guid key) || key == Guid.Empty)
        {
            errors["key"] = _required;
        }

        bool trapped = !string.IsNullOrWhiteSpace(input.Trap);
        if (errors.Count > 0)
        {
            return new ConsultCheck(errors, null, trapped);
        }

        string culture = string.Equals(input.Culture, "en-US", StringComparison.OrdinalIgnoreCase)
            || string.Equals(input.Culture, "en", StringComparison.OrdinalIgnoreCase)
                ? "en-US"
                : "vi-VN";
        return new ConsultCheck(
            errors,
            new ConsultDraft(
                key,
                Hash(name, email, phone, need, message),
                name,
                NullIfEmpty(organisation),
                NullIfEmpty(email),
                NullIfEmpty(phone),
                need,
                NullIfEmpty(topic),
                date,
                guests,
                message,
                culture,
                Source(input.Source)),
            trapped);
    }

    /// <summary>Một địa chỉ thư đơn, có tên miền chứa dấu chấm; không tên hiển thị, không danh sách.</summary>
    public static bool IsEmail(string value) => value.Length <= EmailLimit && EmailShape().IsMatch(value);

    private static string? PhoneError(string value)
    {
        if (value.Length > PhoneLimit)
        {
            return _long;
        }

        if (!PhoneShape().IsMatch(value))
        {
            return _format;
        }

        int digits = value.Count(char.IsAsciiDigit);
        return digits < PhoneDigitsMin ? _short : digits > PhoneDigitsMax ? _long : null;
    }

    private static DateOnly? ParseDate(string? raw, DateOnly today, Dictionary<string, string> errors)
    {
        string value = Line(raw);
        if (value.Length == 0)
        {
            return null;
        }

        if (!DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day))
        {
            errors["preferredDate"] = _format;
            return null;
        }

        if (day < today || day > today.AddYears(DateYears))
        {
            errors["preferredDate"] = _range;
            return null;
        }

        return day;
    }

    private static int? ParseGuests(string? raw, Dictionary<string, string> errors)
    {
        string value = Line(raw);
        if (value.Length == 0)
        {
            return null;
        }

        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int count))
        {
            errors["guests"] = _format;
            return null;
        }

        if (count is < 1 or > GuestsMax)
        {
            errors["guests"] = _range;
            return null;
        }

        return count;
    }

    private static void Require(Dictionary<string, string> errors, string field, string value, int limit)
    {
        if (value.Length == 0)
        {
            errors[field] = _required;
        }

        Optional(errors, field, value, limit);
    }

    private static void Optional(Dictionary<string, string> errors, string field, string value, int limit)
    {
        if (value.Length > limit)
        {
            errors[field] = _long;
        }
    }

    // Trường một dòng: mọi khoảng trắng kể cả xuống dòng gộp thành một dấu cách, bỏ ký tự điều khiển (chặn chèn header).
    private static string Line(string? value) =>
        string.Join(' ', Clean(value).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string Block(string? value) => Clean(value).Trim();

    private static string Clean(string? value)
    {
        string text = (value ?? string.Empty).ReplaceLineEndings("\n");
        return new string([.. text.Where(c => c is '\n' or '\t' || !char.IsControl(c))]);
    }

    // Trang nguồn chỉ nhận đường dẫn nội bộ, bỏ chuỗi truy vấn; "//host" và "/\host" trình duyệt hiểu là địa chỉ ngoài.
    private static string? Source(string? value)
    {
        string source = Line(value);
        int query = source.IndexOfAny(['?', '#']);
        if (query >= 0)
        {
            source = source[..query];
        }

        return source.Length is > 0 and <= SourceLimit
            && source[0] == '/'
            && !source.StartsWith("//", StringComparison.Ordinal)
            && !source.Contains('\\')
            ? source
            : null;
    }

    private static string? NullIfEmpty(string value) => value.Length == 0 ? null : value;

    // Băm chuẩn hóa chữ thường, không gồm mã gửi: cùng nội dung từ hai mã khác nhau vẫn là một yêu cầu.
    private static string Hash(params string[] fields) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            string.Join('\u001f', fields.Select(field => field.ToLowerInvariant())))));

    [GeneratedRegex(@"^[^@\s<>()\[\],;:""\\]+@[^@\s<>()\[\],;:""\\]+\.[^@\s<>()\[\],;:""\\.]+$")]
    private static partial Regex EmailShape();

    [GeneratedRegex(@"^\+?[0-9 ().-]+$")]
    private static partial Regex PhoneShape();
}
