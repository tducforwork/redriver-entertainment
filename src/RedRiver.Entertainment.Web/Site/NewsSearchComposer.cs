using Examine;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Thêm trường chữ đã bỏ dấu cho bài viết vào chỉ mục công khai, mỗi ngôn ngữ một trường.</summary>
public sealed class NewsSearchFields(IExamineManager examine) : INotificationHandler<UmbracoApplicationStartingNotification>
{
    private static readonly string[] _cultures = ["vi-vn", "en-us"];

    public void Handle(UmbracoApplicationStartingNotification notification)
    {
        if (examine.TryGetIndex(Constants.UmbracoIndexes.ExternalIndexName, out IIndex? index)
            && index is BaseIndexProvider provider)
        {
            provider.TransformingIndexValues += AddFields;
        }
    }

    private static void AddFields(object? sender, IndexingItemEventArgs args)
    {
        if (args.ValueSet.ItemType != ArticlePage.ModelTypeAlias)
        {
            return;
        }

        Dictionary<string, IEnumerable<object>> values =
            args.ValueSet.Values.ToDictionary(pair => pair.Key, pair => (IEnumerable<object>)pair.Value);
        foreach (string culture in _cultures)
        {
            string? Read(string alias) =>
                values.TryGetValue($"{alias}_{culture}", out IEnumerable<object>? found)
                    ? found.FirstOrDefault()?.ToString()
                    : null;
            values[NewsSearch.Field(culture)] = [SearchText.IndexValue(Read("nodeName"), Read("summary"))];
        }

        args.SetValues(values);
    }
}

public sealed class NewsSearchComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddScoped<NewsSearch>();
        builder.AddNotificationHandler<UmbracoApplicationStartingNotification, NewsSearchFields>();
    }
}
