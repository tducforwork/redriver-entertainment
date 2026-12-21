using System.Security.Cryptography;

namespace RedRiver.Entertainment.Ticketing.Rules;

/// <summary>Mã đơn, mã truy cập trang xác nhận và mã tham chiếu cho hàng đợi thư.</summary>
public static class BookingCode
{
    public const string Prefix = "RRE-";

    /// <summary>32 ký tự, không có <c>0 O 1 I</c> dễ nhầm khi đọc qua điện thoại.</summary>
    public const string Alphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";

    public const int RandomLength = 6;

    /// <param name="randomIndex">Trả số ngẫu nhiên trong [0, n). Dùng <c>RandomNumberGenerator.GetInt32</c> ở nơi chạy thật.</param>
    public static string Generate(Func<int, int> randomIndex)
    {
        char[] chars = new char[RandomLength];
        for (int i = 0; i < chars.Length; i++)
        {
            chars[i] = Alphabet[randomIndex(Alphabet.Length)];
        }

        return Prefix + new string(chars);
    }

    public static string Generate() => Generate(RandomNumberGenerator.GetInt32);

    public static bool IsWellFormed(string? code) =>
        code is not null
        && code.Length == Prefix.Length + RandomLength
        && code.StartsWith(Prefix, StringComparison.Ordinal)
        && code.AsSpan(Prefix.Length).IndexOfAnyExcept(Alphabet.AsSpan()) < 0;

    /// <summary>128 bit ngẫu nhiên, base64url, 22 ký tự. Là khả năng mở trang xác nhận; không ghi vào log.</summary>
    public static string NewToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(16))
        .TrimEnd('=').Replace('+', '-').Replace('/', '_');

    /// <summary>Mã tham chiếu ổn định cho hàng đợi thư (cột <c>reference</c> là Guid) từ Id đơn.</summary>
    public static Guid Reference(int bookingId) => new(bookingId, 0, 0, [0x52, 0x52, 0x45, 0x42, 0x4B, 0x47, 0x30, 0x31]);
}
