using System.Text.RegularExpressions;
using RedRiver.Entertainment.Core.Consult;

namespace RedRiver.Entertainment.Ticketing.Rules;

public sealed record BookingLine(int TierId, int Quantity);

/// <summary>Dữ liệu thô từ form đặt vé; mọi trường đã đi qua kiểm tra ở <see cref="BookingForm.Check"/>.</summary>
public sealed record BookingInput(
    string? Key,
    string? Culture,
    string? Name,
    string? Phone,
    string? Email,
    string? Note,
    bool Consent,
    IReadOnlyList<BookingLine> Lines,
    string? Trap);

public sealed record BookingDraft(
    Guid Key,
    string Culture,
    string Name,
    string Phone,
    string Email,
    string? Note,
    IReadOnlyList<BookingLine> Lines);

public sealed record BookingCheck(IReadOnlyDictionary<string, string> Errors, BookingDraft? Draft, bool IsTrapped);

/// <summary>Chuẩn hóa và kiểm tra form đặt vé. Máy chủ luôn gọi, kể cả khi trình duyệt đã kiểm.</summary>
public static partial class BookingForm
{
    public const int NameLimit = 100;
    public const int PhoneLimit = 30;
    public const int NoteLimit = 1000;
    public const int PhoneDigitsMin = 8;
    public const int PhoneDigitsMax = 15;
    public const int MaxDistinctLines = 20;

    /// <param name="maxPerBooking">Số vé tối đa mỗi đơn của sự kiện (đọc từ cấu hình bán, không từ trình duyệt).</param>
    public static BookingCheck Check(BookingInput input, int maxPerBooking)
    {
        Dictionary<string, string> errors = [];
        string name = Line(input.Name);
        string phone = Line(input.Phone);
        string email = Line(input.Email);
        string note = Block(input.Note);

        if (name.Length == 0)
        {
            errors["name"] = "required";
        }
        else if (name.Length > NameLimit)
        {
            errors["name"] = "long";
        }

        if (phone.Length == 0)
        {
            errors["phone"] = "required";
        }
        else if (PhoneError(phone) is { } phoneError)
        {
            errors["phone"] = phoneError;
        }

        if (email.Length == 0)
        {
            errors["email"] = "required";
        }
        else if (!ConsultForm.IsEmail(email))
        {
            errors["email"] = email.Length > ConsultForm.EmailLimit ? "long" : "format";
        }

        if (note.Length > NoteLimit)
        {
            errors["note"] = "long";
        }

        if (!input.Consent)
        {
            errors["consent"] = "required";
        }

        if (!Guid.TryParse(input.Key, out Guid key) || key == Guid.Empty)
        {
            errors["key"] = "required";
        }

        List<BookingLine> lines = MergeLines(input.Lines, maxPerBooking, errors);
        bool trapped = !string.IsNullOrWhiteSpace(input.Trap);
        // Trường mồi có giá trị: không bao giờ tạo bản nháp, dù các trường khác hợp lệ.
        if (errors.Count > 0 || trapped)
        {
            return new BookingCheck(errors, null, trapped);
        }

        string culture = input.Culture is { } c && (c.Equals("en", StringComparison.OrdinalIgnoreCase)
            || c.Equals("en-US", StringComparison.OrdinalIgnoreCase))
            ? "en"
            : "vi";
        return new BookingCheck(errors, new BookingDraft(key, culture, name, phone, email, note.Length == 0 ? null : note, lines), trapped);
    }

    private static List<BookingLine> MergeLines(IReadOnlyList<BookingLine> raw, int maxPerBooking, Dictionary<string, string> errors)
    {
        Dictionary<int, long> merged = [];
        foreach (BookingLine line in raw)
        {
            if (line.Quantity < 0 || line.Quantity > maxPerBooking)
            {
                errors["tickets"] = "range";
                return [];
            }

            if (line.Quantity > 0)
            {
                merged[line.TierId] = merged.GetValueOrDefault(line.TierId) + line.Quantity;
            }
        }

        if (merged.Count == 0)
        {
            errors["tickets"] = "required";
            return [];
        }

        if (merged.Count > MaxDistinctLines || merged.Values.Sum() > maxPerBooking)
        {
            errors["tickets"] = "range";
            return [];
        }

        return [.. merged.OrderBy(pair => pair.Key).Select(pair => new BookingLine(pair.Key, (int)pair.Value))];
    }

    private static string? PhoneError(string value)
    {
        if (value.Length > PhoneLimit)
        {
            return "long";
        }

        if (!PhoneShape().IsMatch(value))
        {
            return "format";
        }

        int digits = value.Count(char.IsAsciiDigit);
        return digits < PhoneDigitsMin ? "short" : digits > PhoneDigitsMax ? "long" : null;
    }

    // Trường một dòng: mọi khoảng trắng kể cả xuống dòng gộp thành một dấu cách, bỏ ký tự điều khiển (chặn chèn header thư).
    private static string Line(string? value) =>
        string.Join(' ', Clean(value).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string Block(string? value) => Clean(value).Trim();

    private static string Clean(string? value)
    {
        string text = (value ?? string.Empty).ReplaceLineEndings("\n");
        return new string([.. text.Where(c => c is '\n' or '\t' || !char.IsControl(c))]);
    }

    [GeneratedRegex(@"^\+?[0-9 ().-]+$")]
    private static partial Regex PhoneShape();
}
