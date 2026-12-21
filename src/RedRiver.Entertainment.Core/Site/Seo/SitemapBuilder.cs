using System.Text;
using System.Xml;

namespace RedRiver.Entertainment.Core.Site.Seo;

/// <summary>Một bản ngôn ngữ của trang: mã ngôn ngữ (<c>vi</c>, <c>en</c>) và địa chỉ tuyệt đối.</summary>
public sealed record SitemapAlternate(string Language, string Url);

/// <summary>Một địa chỉ trong sitemap kèm các bản ngôn ngữ thay thế (gồm cả chính nó) và ngày sửa gần nhất.</summary>
public sealed record SitemapEntry(string Url, DateTimeOffset? LastModified, IReadOnlyList<SitemapAlternate> Alternates);

public static class SitemapBuilder
{
    private const string _ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
    private const string _xhtml = "http://www.w3.org/1999/xhtml";

    // Giới hạn của giao thức sitemap.
    public const int MaxEntries = 50000;

    public static string Build(IEnumerable<SitemapEntry> entries)
    {
        StringBuilder text = new();
        XmlWriterSettings settings = new() { Indent = true, Encoding = new UTF8Encoding(false), OmitXmlDeclaration = false };
        using (StringWriter stringWriter = new Utf8StringWriter(text))
        using (XmlWriter xml = XmlWriter.Create(stringWriter, settings))
        {
            xml.WriteStartDocument();
            xml.WriteStartElement("urlset", _ns);
            xml.WriteAttributeString("xmlns", "xhtml", null, _xhtml);
            foreach (SitemapEntry entry in entries.DistinctBy(entry => entry.Url).Take(MaxEntries))
            {
                xml.WriteStartElement("url");
                xml.WriteElementString("loc", entry.Url);
                if (entry.LastModified is { } modified)
                {
                    xml.WriteElementString("lastmod", modified.UtcDateTime.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
                }

                foreach (SitemapAlternate alternate in entry.Alternates)
                {
                    xml.WriteStartElement("xhtml", "link", _xhtml);
                    xml.WriteAttributeString("rel", "alternate");
                    xml.WriteAttributeString("hreflang", alternate.Language);
                    xml.WriteAttributeString("href", alternate.Url);
                    xml.WriteEndElement();
                }

                xml.WriteEndElement();
            }

            xml.WriteEndElement();
            xml.WriteEndDocument();
        }

        return text.ToString();
    }

    // StringWriter báo UTF-16; khai báo XML phải là UTF-8 vì máy chủ gửi UTF-8.
    private sealed class Utf8StringWriter(StringBuilder builder) : StringWriter(builder)
    {
        public override Encoding Encoding => new UTF8Encoding(false);
    }
}
