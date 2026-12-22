using RedRiver.Entertainment.Web.Site.Seo;
using Umbraco.Cms.Core.Composing;

namespace RedRiver.Entertainment.Web.Site;

public sealed class SiteComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddScoped<SiteContextFactory>();
        builder.Services.Configure<SeoOptions>(builder.Config.GetSection(SeoOptions.Section));
        builder.Services.AddScoped<SeoHeadFactory>();
        builder.SetContentLastChanceFinder<NotFoundContentFinder>();
    }
}
