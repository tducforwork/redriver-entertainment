using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using RedRiver.Entertainment.Ticketing.Model;

namespace RedRiver.Entertainment.Ticketing.Tests;

// Chỉ kiểm cấu hình model (không mở kết nối). Hành vi trên SQL Server thật nằm ở test tích hợp của P08-T03.
public class ModelTests
{
    private static IModel Build()
    {
        DbContextOptions<TicketingDbContext> options = new DbContextOptionsBuilder<TicketingDbContext>()
            .UseSqlServer("Server=.;Database=khong-mo-ket-noi;Integrated Security=true")
            .Options;
        using TicketingDbContext context = new(options);
        return context.GetService<IDesignTimeModel>().Model;
    }

    private static IEntityType Entity<T>(IModel model) => model.FindEntityType(typeof(T))!;

    [Fact]
    public void Five_tables_live_in_schema_ticketing()
    {
        IModel model = Build();
        (Type Type, string Table)[] expected =
        [
            (typeof(TicketEvent), "TicketEvents"),
            (typeof(TicketTier), "TicketTiers"),
            (typeof(Booking), "Bookings"),
            (typeof(BookingItem), "BookingItems"),
            (typeof(BookingEvent), "BookingEvents"),
        ];
        foreach ((Type type, string table) in expected)
        {
            IEntityType entity = model.FindEntityType(type)!;
            Assert.Equal("ticketing", entity.GetSchema());
            Assert.Equal(table, entity.GetTableName());
        }
    }

    [Fact]
    public void Email_outbox_is_mapped_but_excluded_from_migrations()
    {
        IEntityType outbox = Entity<EmailOutboxRow>(Build());
        Assert.Equal("rrEmailOutbox", outbox.GetTableName());
        Assert.Equal("dbo", outbox.GetSchema());
        Assert.True(outbox.IsTableExcludedFromMigrations());
    }

    [Fact]
    public void Email_outbox_columns_match_the_table_created_by_the_umbraco_migration()
    {
        // Phải trùng cột của EmailOutboxRow ở Web/Consult/ConsultRows.cs (bảng do migration rre-consult-1 tạo).
        string[] expected =
        [
            "id", "kind", "reference", "recipients", "replyTo", "subject", "body", "html", "status", "createdUtc",
            "attempts", "nextAttemptUtc", "lockedUntilUtc", "errorCode", "sentUtc",
        ];
        IEntityType outbox = Entity<EmailOutboxRow>(Build());
        string[] actual = [.. outbox.GetProperties().Select(p => p.GetColumnName())];
        Assert.Equal(expected.Order(), actual.Order());
    }

    [Fact]
    public void Booking_code_and_submission_key_and_content_key_are_unique()
    {
        IModel model = Build();
        Assert.Contains(Entity<Booking>(model).GetIndexes(), i => i.IsUnique && i.Properties.Single().Name == nameof(Booking.Code));
        Assert.Contains(Entity<Booking>(model).GetIndexes(), i => i.IsUnique && i.Properties.Single().Name == nameof(Booking.SubmissionKey));
        Assert.Contains(Entity<TicketEvent>(model).GetIndexes(), i => i.IsUnique && i.Properties.Single().Name == nameof(TicketEvent.ContentKey));
    }

    [Fact]
    public void Money_and_quantities_have_check_constraints()
    {
        IModel model = Build();
        Assert.Contains(Entity<TicketTier>(model).GetCheckConstraints(), c => c.Name == "CK_TicketTiers_Price");
        Assert.Contains(Entity<TicketTier>(model).GetCheckConstraints(), c => c.Name == "CK_TicketTiers_Capacity");
        Assert.Contains(Entity<BookingItem>(model).GetCheckConstraints(), c => c.Name == "CK_BookingItems_Quantity");
        Assert.Contains(Entity<BookingItem>(model).GetCheckConstraints(), c => c.Name == "CK_BookingItems_UnitPrice");
        Assert.Contains(Entity<Booking>(model).GetCheckConstraints(), c => c.Name == "CK_Bookings_Total");
        Assert.Contains(Entity<TicketEvent>(model).GetCheckConstraints(), c => c.Name == "CK_TicketEvents_MaxPerBooking");
    }

    [Fact]
    public void Money_is_stored_as_whole_vnd_in_bigint()
    {
        IModel model = Build();
        Assert.Equal("bigint", Entity<TicketTier>(model).FindProperty(nameof(TicketTier.Price))!.GetColumnType());
        Assert.Equal("bigint", Entity<Booking>(model).FindProperty(nameof(Booking.Total))!.GetColumnType());
        Assert.Equal("bigint", Entity<BookingItem>(model).FindProperty(nameof(BookingItem.UnitPrice))!.GetColumnType());
    }

    [Fact]
    public void Ticket_tier_has_row_version_concurrency_token() =>
        Assert.True(Entity<TicketTier>(Build()).FindProperty(nameof(TicketTier.RowVersion))!.IsConcurrencyToken);

    [Fact]
    public void Status_is_stored_as_text_not_number()
    {
        IModel model = Build();
        Assert.Equal(typeof(string), Entity<Booking>(model).FindProperty(nameof(Booking.Status))!.GetProviderClrType());
        Assert.Equal(typeof(string), Entity<BookingEvent>(model).FindProperty(nameof(BookingEvent.ToStatus))!.GetProviderClrType());
    }

    [Fact]
    public void Booking_items_snapshot_tier_names_and_price()
    {
        IEntityType item = Entity<BookingItem>(Build());
        Assert.NotNull(item.FindProperty(nameof(BookingItem.TierNameVi)));
        Assert.NotNull(item.FindProperty(nameof(BookingItem.TierNameEn)));
        Assert.NotNull(item.FindProperty(nameof(BookingItem.UnitPrice)));
    }

    [Fact]
    public void Times_are_utc_datetime2()
    {
        IModel model = Build();
        Assert.Equal("datetime2", Entity<Booking>(model).FindProperty(nameof(Booking.CreatedUtc))!.GetColumnType());
        Assert.Equal("datetime2", Entity<TicketEvent>(model).FindProperty(nameof(TicketEvent.OpenFromUtc))!.GetColumnType());
    }

    [Fact]
    public void Deleting_a_tier_with_booking_items_is_restricted() =>
        Assert.Equal(
            DeleteBehavior.Restrict,
            Entity<BookingItem>(Build()).GetForeignKeys().Single(k => k.PrincipalEntityType.ClrType == typeof(TicketTier)).DeleteBehavior);
}

public class MigrationTests
{
    [Fact]
    public void Initial_migration_never_touches_the_shared_email_outbox_table()
    {
        Migration migration = new RedRiver.Entertainment.Ticketing.Migrations.InitialTicketing();
        IEnumerable<string?> tables = migration.UpOperations.Concat(migration.DownOperations)
            .Select(operation => operation switch
            {
                Microsoft.EntityFrameworkCore.Migrations.Operations.CreateTableOperation o => o.Name,
                Microsoft.EntityFrameworkCore.Migrations.Operations.DropTableOperation o => o.Name,
                Microsoft.EntityFrameworkCore.Migrations.Operations.AlterTableOperation o => o.Name,
                Microsoft.EntityFrameworkCore.Migrations.Operations.AddColumnOperation o => o.Table,
                Microsoft.EntityFrameworkCore.Migrations.Operations.CreateIndexOperation o => o.Table,
                _ => null,
            });
        Assert.DoesNotContain("rrEmailOutbox", tables);
        Assert.NotEmpty(migration.UpOperations);
    }

    [Fact]
    public void Initial_migration_creates_exactly_the_five_ticketing_tables()
    {
        Migration migration = new RedRiver.Entertainment.Ticketing.Migrations.InitialTicketing();
        string[] created = [.. migration.UpOperations
            .OfType<Microsoft.EntityFrameworkCore.Migrations.Operations.CreateTableOperation>()
            .Select(o => $"{o.Schema}.{o.Name}")];
        Assert.Equal(
            ["ticketing.BookingEvents", "ticketing.BookingItems", "ticketing.Bookings", "ticketing.TicketEvents", "ticketing.TicketTiers"],
            created.Order());
    }
}
