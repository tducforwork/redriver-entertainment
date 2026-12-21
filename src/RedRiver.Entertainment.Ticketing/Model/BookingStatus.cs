namespace RedRiver.Entertainment.Ticketing.Model;

/// <summary>Trạng thái đơn (mục 4.7). Lưu dưới dạng chữ để đọc được trong database và không lệch khi thêm giá trị.</summary>
public enum BookingStatus
{
    New,
    Contacted,
    Paid,
    Cancelled,
}
