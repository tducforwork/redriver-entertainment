using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Web.Site;

public sealed record PagerLink(int Number, string Url, bool IsCurrent);

/// <summary>Phân trang: màn rộng hiện số trang, màn hẹp hiện <see cref="Position"/> cùng Trước, Sau.</summary>
public sealed record PagerView(string Position, string? PreviousUrl, string? NextUrl, IReadOnlyList<PagerLink> Pages)
{
    /// <summary>null khi chỉ có một trang.</summary>
    public static PagerView? From<T>(Paged<T> paged, Func<int, string> url, string pageLabel) =>
        paged.TotalPages < 2
            ? null
            : new PagerView(
                $"{pageLabel} {paged.Page}/{paged.TotalPages}",
                paged.Page > 1 ? url(paged.Page - 1) : null,
                paged.Page < paged.TotalPages ? url(paged.Page + 1) : null,
                [.. Enumerable.Range(1, paged.TotalPages)
                    .Select(number => new PagerLink(number, url(number), number == paged.Page))]);
}
