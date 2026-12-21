using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing.Model;

namespace RedRiver.Entertainment.Ticketing.Tests;

/// <summary>Test tích hợp chạy trên SQL Server LocalDB: mỗi lớp test có một database tạm, xóa khi xong.</summary>
public sealed class SqlFixture : IAsyncLifetime
{
    private const string _server = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true;Connect Timeout=10";

    private static readonly Lazy<bool> _available = new(Probe);

    private readonly string _database = $"RedRiverEntTest_{Guid.NewGuid():N}";

    public static bool Available => _available.Value;

    public string ConnectionString => $"{_server};Database={_database}";

    public IDbContextFactory<TicketingDbContext> Factory { get; private set; } = null!;

    private static bool Probe()
    {
        try
        {
            using SqlConnection connection = new(_server + ";Database=master");
            connection.Open();
            return true;
        }
        catch (SqlException)
        {
            return false;
        }
    }

    public async Task InitializeAsync()
    {
        if (!Available)
        {
            return;
        }

        await ExecuteMasterAsync($"CREATE DATABASE [{_database}]");
        await using (SqlConnection connection = new(ConnectionString))
        {
            await connection.OpenAsync();
            // Cùng cột với bảng Umbraco migration rre-consult-1 tạo ở Phase 7 (kiểu datetime như NPoco).
            await using SqlCommand command = new(
                """
                CREATE TABLE dbo.rrEmailOutbox (
                    id uniqueidentifier NOT NULL CONSTRAINT PK_rrEmailOutbox PRIMARY KEY,
                    kind nvarchar(32) NOT NULL, reference uniqueidentifier NOT NULL, recipients nvarchar(2000) NOT NULL,
                    replyTo nvarchar(254) NULL, subject nvarchar(300) NOT NULL, body nvarchar(max) NOT NULL, html nvarchar(max) NULL,
                    status int NOT NULL, createdUtc datetime NOT NULL, attempts int NOT NULL, nextAttemptUtc datetime NULL,
                    lockedUntilUtc datetime NULL, errorCode nvarchar(100) NULL, sentUtc datetime NULL)
                """,
                connection);
            await command.ExecuteNonQueryAsync();
        }

        Factory = new LocalDbFactory(ConnectionString);
        await using TicketingDbContext db = await Factory.CreateDbContextAsync();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (!Available)
        {
            return;
        }

        SqlConnection.ClearAllPools();
        await ExecuteMasterAsync(
            $"ALTER DATABASE [{_database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_database}]");
    }

    private static async Task ExecuteMasterAsync(string sql)
    {
        await using SqlConnection connection = new(_server + ";Database=master");
        await connection.OpenAsync();
        await using SqlCommand command = new(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private sealed class LocalDbFactory(string connectionString) : IDbContextFactory<TicketingDbContext>
    {
        public TicketingDbContext CreateDbContext() =>
            new(new DbContextOptionsBuilder<TicketingDbContext>().UseTicketing(connectionString).Options);
    }
}

/// <summary>Bỏ qua (có lý do hiện trong kết quả) khi máy không có LocalDB.</summary>
public sealed class SqlFactAttribute : FactAttribute
{
    public SqlFactAttribute()
    {
        if (!SqlFixture.Available)
        {
            Skip = "Không có SQL Server LocalDB: test tích hợp bị bỏ qua (không phải đã đạt).";
        }
    }
}
