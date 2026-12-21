using System.Net;
using System.Text.RegularExpressions;

namespace RedRiver.Entertainment.Core.Site;

public sealed record Heading(string Id, string Text, int Level);

public sealed record Outline(string Html, IReadOnlyList<Heading> Headings)
{
    public bool ShowContents => Headings.Count >= 3;
}

/// <summary>Gắn id cho tiêu đề H2/H3 và cho ảnh tải trễ. Đầu vào là HTML do ô soạn Tiptap sinh ra.</summary>
public static partial class ArticleOutline
{
    public static Outline Build(string? html, IEnumerable<string> reservedIds)
    {
        HashSet<string> used = [.. reservedIds];
        List<Heading> headings = [];
        string result = HeadingTag().Replace(html ?? string.Empty, match =>
        {
            string text = WebUtility.HtmlDecode(AnyTag().Replace(match.Groups["inner"].Value, string.Empty)).Trim();
            if (text.Length == 0)
            {
                return match.Value;
            }

            string stem = SearchText.Slug(text) ?? "muc";
            string id = stem;
            for (int n = 2; !used.Add(id); n++)
            {
                id = $"{stem}-{n}";
            }

            string level = match.Groups["level"].Value;
            headings.Add(new Heading(id, text, level == "2" ? 2 : 3));
            return $"<h{level} id=\"{id}\">{match.Groups["inner"].Value}</h{level}>";
        });
        result = ImageTag().Replace(result, "<img loading=\"lazy\" decoding=\"async\" ");
        return new Outline(result, headings);
    }

    [GeneratedRegex(
        @"<h(?<level>[23])(?:\s[^>]*)?>(?<inner>.*?)</h\k<level>>",
        RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex HeadingTag();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex AnyTag();

    [GeneratedRegex(@"<img\s+(?![^>]*\bloading=)", RegexOptions.IgnoreCase)]
    private static partial Regex ImageTag();
}
