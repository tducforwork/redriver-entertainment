using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using RedRiver.Entertainment.Ticketing;
using RedRiver.Entertainment.Ticketing.Model;

namespace TicketingDesign;

/// <summary>
/// Cho dotnet-ef tạo <see cref="TicketingDbContext"/> lúc thiết kế. Chuỗi kết nối chỉ dùng để chọn nhà cung cấp SQL Server khi
/// sinh migration và script; lệnh "migrations add" và "migrations script" không mở kết nối.
/// </summary>
public sealed class DesignTimeFactory : IDesignTimeDbContextFactory<TicketingDbContext>
{
    public TicketingDbContext CreateDbContext(string[] args)
    {
        string connection = Environment.GetEnvironmentVariable("RRE_TICKETING_CONNECTION")
            ?? "Server=.;Database=RedRiverEntDesign;Integrated Security=true;TrustServerCertificate=true";
        DbContextOptions<TicketingDbContext> options = new DbContextOptionsBuilder<TicketingDbContext>()
            .UseTicketing(connection)
            .Options;
        return new TicketingDbContext(options);
    }
}

internal static class Program
{
    // dotnet-ef cần dự án khởi động có điểm vào; không làm gì khi chạy trực tiếp.
    private static void Main()
    {
    }
}
