using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

public sealed record ImageView(string Url, int Width, int Height, string Alt)
{
    /// <summary>Ảnh thu về bề rộng cho trước, giữ tỉ lệ; null khi chưa chọn ảnh.</summary>
    public static ImageView? From(MediaWithCrops? media, int width, string alt = "")
    {
        if (media is null || media.GetCropUrl(width: width) is not { Length: > 0 } url)
        {
            return null;
        }

        int sourceWidth = media.Content.Value<int>("umbracoWidth");
        int sourceHeight = media.Content.Value<int>("umbracoHeight");
        int height = sourceWidth > 0 ? (int)Math.Round((double)width * sourceHeight / sourceWidth) : 0;
        return new ImageView(url, width, height, alt);
    }
}

/// <summary>Banner trang con: ảnh tràn viền, breadcrumb và một H1.</summary>
public sealed record BannerView(string Title, ImageView? Image, SiteContext Site)
{
    public static BannerView For(IPublishedContent page, SiteContext site)
    {
        string? hero = (page as ICompHero)?.HeroTitle;
        MediaWithCrops? image = (page as ICompHero)?.HeroImage ?? (page as HomePage)?.HeroImage;
        string title = string.IsNullOrWhiteSpace(hero) ? page.Name(site.Culture) : hero;
        return new BannerView(title, ImageView.From(image, 1600), site);
    }
}
