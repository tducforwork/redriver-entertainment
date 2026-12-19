namespace RedRiver.Entertainment.Core.Site;

public sealed record Paged<T>(IReadOnlyList<T> Items, int Page, int TotalPages)
{
    public static Paged<T> Slice(IReadOnlyList<T> all, int page, int size)
    {
        int total = Math.Max(1, (all.Count + size - 1) / size);
        int current = Math.Clamp(page, 1, total);
        return new Paged<T>([.. all.Skip((current - 1) * size).Take(size)], current, total);
    }
}
