namespace RedRiver.Entertainment.Web.Ticketing;

/// <summary>Cho biết migration đặt vé đã chạy xong; endpoint đặt vé trả 503 khi chưa sẵn sàng.</summary>
public sealed class TicketingDatabaseState
{
    private volatile bool _ready;

    public bool IsReady => _ready;

    public void MarkReady() => _ready = true;
}
