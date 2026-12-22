using System.Globalization;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

public sealed record ImageView(string Url, int Width, int Height, string Alt, string? SrcSet = null)
{
    /// <summary>Chất lượng JPEG/WebP khi cắt ảnh (mặc định của ImageSharp là 75): 70 giảm vài chục phần trăm dung lượng, mắt thường khó thấy.</summary>
    public const int Quality = 70;

    /// <summary>Ảnh thu về bề rộng cho trước, giữ tỉ lệ; null khi chưa chọn ảnh.</summary>
    public static ImageView? From(MediaWithCrops? media, int width, string alt = "")
    {
        if (media is null || media.GetCropUrl(width: width, quality: Quality) is not { Length: > 0 } url)
        {
            return null;
        }

        int sourceWidth = media.Content.Value<int>("umbracoWidth");
        int sourceHeight = media.Content.Value<int>("umbracoHeight");
        int height = sourceWidth > 0 ? (int)Math.Round((double)width * sourceHeight / sourceWidth) : 0;
        string pageAlt = AltText.Pick(
            alt,
            media.Content.Value<string>("altTextVi"),
            media.Content.Value<string>("altTextEn"),
            CultureInfo.CurrentUICulture.Name);
        string? srcSet = ResponsiveImages.SrcSet(width, sourceWidth, step => media.GetCropUrl(width: step, quality: Quality) ?? url);
        return new ImageView(url, width, height, pageAlt, srcSet);
    }
}

/// <summary>Banner trang con: ảnh tràn viền, breadcrumb và một H1.</summary>
public sealed record BannerView(string Title, ImageView? Image, SiteContext Site, ImageView? MobileImage = null)
{
    public static BannerView For(IPublishedContent page, SiteContext site)
    {
        string? hero = (page as ICompHero)?.HeroTitle;
        MediaWithCrops? image = (page as ICompHero)?.HeroImage ?? (page as HomePage)?.HeroImage;
        string title = string.IsNullOrWhiteSpace(hero) ? page.Name(site.Culture) : hero;
        MediaWithCrops? mobile = (page as ICompHero)?.HeroImageMobile ?? (page as HomePage)?.HeroImageMobile;
        return new BannerView(title, ImageView.From(image, 1600), site, ImageView.From(mobile, 768));
    }
}

public sealed record EventCardView(
    string Title,
    string Url,
    DateTimeOffset Start,
    string Venue,
    Core.Events.TicketBadge Badge,
    ImageView? Image,
    string Culture);

public sealed record NewsCardView(
    string Title,
    string Url,
    DateTime Date,
    string Summary,
    ImageView? Image,
    bool IsAlbum = false);

/// <summary>Một ô trong lưới ảnh: ảnh mở lightbox, hoặc video YouTube chỉ tải khi nhấn.</summary>
public sealed record GalleryItemView(ImageView? Image, string Caption, string? VideoUrl);

public sealed record FactView(string Label, string Value);

public sealed record PartnerView(string Name, ImageView Logo, string? Url);

public sealed record LinkTileView(string Title, string Url, string? Text, ImageView? Image);

public sealed record ServiceView(string Title, string? Text, ImageView? Image);

public sealed record CtaView(string Title, string? Text, string ButtonLabel, string Url, ImageView? Image);
