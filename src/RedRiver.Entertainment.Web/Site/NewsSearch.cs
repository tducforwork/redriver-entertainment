using System.Globalization;
using Examine;
using Examine.Search;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Tìm bài viết trên chỉ mục công khai, không phân biệt dấu. Theo redriverco.</summary>
public sealed class NewsSearch(IExamineManager examine, ILogger<NewsSearch> logger)
{
    private const int _limit = 500;

    public static string Field(string culture) => $"rreSearch_{culture.ToLowerInvariant()}";

    /// <summary>Id bài khớp mọi từ; null khi chỉ mục lỗi.</summary>
    public IReadOnlySet<int>? Find(string text, string culture)
    {
        IReadOnlyList<string> tokens = SearchText.Tokens(text);
        if (tokens.Count == 0)
        {
            return new HashSet<int>();
        }

        try
        {
            if (!examine.TryGetIndex(Constants.UmbracoIndexes.ExternalIndexName, out IIndex? index))
            {
                return null;
            }

            IBooleanOperation query = index.Searcher.CreateQuery("content").NodeTypeAlias(ArticlePage.ModelTypeAlias);
            foreach (string token in tokens)
            {
                query = query.And().Field(Field(culture), SearchText.Term(token).MultipleCharacterWildcard());
            }

            return query.Execute(QueryOptions.SkipTake(0, _limit))
                .Select(result => int.Parse(result.Id, CultureInfo.InvariantCulture))
                .ToHashSet();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Tìm kiếm Tin tức lỗi");
            return null;
        }
    }
}
