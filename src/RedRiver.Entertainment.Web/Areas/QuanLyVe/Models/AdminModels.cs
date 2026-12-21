using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;

namespace RedRiver.Entertainment.Web.Areas.QuanLyVe.Models;

/// <summary>Thông tin trang sự kiện trong Umbraco: tên và liên kết sang trang soạn trong Backoffice.</summary>
public sealed record EventInfo(string Title, string EditUrl);

public sealed record EventRow(EventSummary Summary, EventInfo? Info);

public sealed record UnconfiguredRow(Guid Key, string Title);

public sealed record IndexModel(
    IReadOnlyList<EventRow> Events, IReadOnlyList<UnconfiguredRow> Unconfigured, int FailedEmails, bool HasRecipients);

public sealed record EventModel(EventDetail Detail, EventInfo? Info, IReadOnlyList<StatusStat> Stats, string? Message);

public sealed record OrdersModel(
    BookingFilter Filter, BookingPage Page, IReadOnlyList<EventRow> Events, IReadOnlyDictionary<Guid, string> Titles);

public sealed record OrderModel(BookingDetail Detail, EventInfo? Info, string? Message);

public sealed class ConfigForm
{
    public bool SalesEnabled { get; set; }

    public string? OpenFrom { get; set; }

    public string? CloseAt { get; set; }

    public int MaxPerBooking { get; set; }

    public string? PaymentNoteVi { get; set; }

    public string? PaymentNoteEn { get; set; }
}

public sealed class TierForm
{
    public int? TierId { get; set; }

    public string? NameVi { get; set; }

    public string? NameEn { get; set; }

    public string? DescriptionVi { get; set; }

    public string? DescriptionEn { get; set; }

    public long Price { get; set; }

    public int Capacity { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }
}

public sealed class StatusForm
{
    public BookingStatus Expected { get; set; }

    public BookingStatus To { get; set; }

    public string? Note { get; set; }
}

/// <summary>Một ô nhập trong biểu mẫu quản lý; <c>Rows</c> &gt; 0 là ô nhiều dòng.</summary>
public sealed record Field(
    string Label,
    string Name,
    string? Value,
    string Type = "text",
    bool Disabled = false,
    bool Required = false,
    int? Min = null,
    int? Max = null,
    int? MaxLength = null,
    int Rows = 0);

/// <summary>Ô tích chọn có kèm giá trị ẩn <c>false</c> để biểu mẫu luôn gửi được trạng thái tắt.</summary>
public sealed record Check(string Label, string Name, bool Checked, bool Disabled);

/// <summary>Biểu mẫu một hạng vé (sửa hạng có sẵn hoặc thêm hạng mới).</summary>
public sealed record TierEditor(int EventId, TierDetail? Tier, int SortOrder, bool CanManage);
