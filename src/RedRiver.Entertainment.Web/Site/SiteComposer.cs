using Umbraco.Cms.Core.Composing;

namespace RedRiver.Entertainment.Web.Site;

public sealed class SiteComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddScoped<SiteContextFactory>();
        builder.SetContentLastChanceFinder<NotFoundContentFinder>();
    }
}
