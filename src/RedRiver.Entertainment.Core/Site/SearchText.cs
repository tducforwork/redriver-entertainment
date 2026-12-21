using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace RedRiver.Entertainment.Core.Site;

/// <summary>Chuẩn hóa chữ để tìm tiếng Việt có và không dấu.</summary>
public static partial class SearchText
{
    public static string Fold(string? text)
    {
        StringBuilder folded = new();
        foreach (char c in (text ?? string.Empty).ToLowerInvariant().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                folded.Append(c == 'đ' ? 'd' : c);
            }
        }

        return folded.ToString().Normalize(NormalizationForm.FormC);
    }

    public static IReadOnlyList<string> Tokens(string? text) => [.. Words(text).Distinct()];

    /// <summary>Tiền tố x giữ lại các từ mà bộ phân tích coi là từ dừng tiếng Anh (an, to, in).</summary>
    public static string Term(string token) => "x" + token;

    public static string IndexValue(params string?[] texts) =>
        string.Join(' ', texts.SelectMany(Words).Select(Term));

    public static string? Slug(string? text)
    {
        string slug = string.Join('-', Words(text));
        return slug.Length == 0 ? null : slug;
    }

    private static IEnumerable<string> Words(string? text) => Word().Matches(Fold(text)).Select(match => match.Value);

    [GeneratedRegex("[a-z0-9]+")]
    private static partial Regex Word();
}
