using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing.Model;

namespace RedRiver.Entertainment.Ticketing;

/// <summary>Cấu hình kết nối dùng chung cho website và công cụ sinh migration, để hai nơi không lệch nhau.</summary>
public static class TicketingDatabase
{
    public static DbContextOptionsBuilder UseTicketing(this DbContextOptionsBuilder builder, string connectionString) =>
        builder.UseSqlServer(connectionString, Configure);

    public static DbContextOptionsBuilder<TContext> UseTicketing<TContext>(
        this DbContextOptionsBuilder<TContext> builder,
        string connectionString)
        where TContext : DbContext =>
        builder.UseSqlServer(connectionString, Configure);

    private static void Configure(Microsoft.EntityFrameworkCore.Infrastructure.SqlServerDbContextOptionsBuilder sql) =>
        sql.MigrationsHistoryTable("__EFMigrationsHistory", TicketingDbContext.Schema);
}
