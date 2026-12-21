namespace RedRiver.Entertainment.Ticketing.Model;

public sealed class TicketTier
{
    public const int NameLimit = 150;
    public const int DescriptionLimit = 500;

    public int Id { get; set; }

    public int TicketEventId { get; set; }

    public TicketEvent TicketEvent { get; set; } = null!;

    public string NameVi { get; set; } = string.Empty;

    public string NameEn { get; set; } = string.Empty;

    public string? DescriptionVi { get; set; }

    public string? DescriptionEn { get; set; }

    /// <summary>Giá VND, số nguyên không âm; 0 là vé miễn phí.</summary>
    public long Price { get; set; }

    public int Capacity { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public byte[] RowVersion { get; set; } = [];
}
