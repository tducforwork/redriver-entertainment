using Microsoft.EntityFrameworkCore;

namespace RedRiver.Entertainment.Ticketing.Model;

/// <summary>Dữ liệu đặt vé: schema <c>ticketing</c> trong database của website (mục 4.7 kế hoạch website).</summary>
public sealed class TicketingDbContext(DbContextOptions<TicketingDbContext> options) : DbContext(options)
{
    public const string Schema = "ticketing";

    public DbSet<TicketEvent> TicketEvents => Set<TicketEvent>();

    public DbSet<TicketTier> TicketTiers => Set<TicketTier>();

    public DbSet<Booking> Bookings => Set<Booking>();

    public DbSet<BookingItem> BookingItems => Set<BookingItem>();

    public DbSet<BookingEvent> BookingEvents => Set<BookingEvent>();

    /// <summary>Bảng dùng chung của Phase 7, chỉ để ghi thư cùng giao dịch với đơn.</summary>
    public DbSet<EmailOutboxRow> EmailOutbox => Set<EmailOutboxRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<TicketEvent>(entity =>
        {
            entity.ToTable("TicketEvents", table => table.HasCheckConstraint(
                "CK_TicketEvents_MaxPerBooking",
                "[MaxPerBooking] BETWEEN 1 AND 100"));
            entity.HasIndex(e => e.ContentKey).IsUnique();
            entity.Property(e => e.OpenFromUtc).HasColumnType("datetime2");
            entity.Property(e => e.CloseAtUtc).HasColumnType("datetime2");
            entity.Property(e => e.CreatedUtc).HasColumnType("datetime2");
            entity.Property(e => e.UpdatedUtc).HasColumnType("datetime2");
            entity.Property(e => e.PaymentNoteVi).HasMaxLength(TicketEvent.PaymentNoteLimit);
            entity.Property(e => e.PaymentNoteEn).HasMaxLength(TicketEvent.PaymentNoteLimit);
            entity.HasMany(e => e.Tiers).WithOne(t => t.TicketEvent).HasForeignKey(t => t.TicketEventId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(e => e.Bookings).WithOne(b => b.TicketEvent).HasForeignKey(b => b.TicketEventId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TicketTier>(entity =>
        {
            entity.ToTable("TicketTiers", table =>
            {
                table.HasCheckConstraint("CK_TicketTiers_Price", "[Price] >= 0");
                table.HasCheckConstraint("CK_TicketTiers_Capacity", "[Capacity] >= 0");
            });
            entity.HasIndex(t => new { t.TicketEventId, t.SortOrder });
            entity.Property(t => t.NameVi).HasMaxLength(TicketTier.NameLimit).IsRequired();
            entity.Property(t => t.NameEn).HasMaxLength(TicketTier.NameLimit).IsRequired();
            entity.Property(t => t.DescriptionVi).HasMaxLength(TicketTier.DescriptionLimit);
            entity.Property(t => t.DescriptionEn).HasMaxLength(TicketTier.DescriptionLimit);
            entity.Property(t => t.Price).HasColumnType("bigint");
            entity.Property(t => t.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("Bookings", table => table.HasCheckConstraint("CK_Bookings_Total", "[Total] >= 0"));
            entity.HasIndex(b => b.Code).IsUnique();
            entity.HasIndex(b => b.SubmissionKey).IsUnique();
            entity.HasIndex(b => new { b.TicketEventId, b.Status, b.CreatedUtc });
            entity.Property(b => b.Code).HasMaxLength(Booking.CodeLength).IsUnicode(false).IsRequired();
            entity.Property(b => b.Name).HasMaxLength(Booking.NameLimit).IsRequired();
            entity.Property(b => b.Phone).HasMaxLength(Booking.PhoneLimit).IsRequired();
            entity.Property(b => b.Email).HasMaxLength(Booking.EmailLimit).IsRequired();
            entity.Property(b => b.Note).HasMaxLength(Booking.NoteLimit);
            entity.Property(b => b.Total).HasColumnType("bigint");
            entity.Property(b => b.Status).HasConversion<string>().HasMaxLength(16).IsUnicode(false);
            entity.Property(b => b.Culture).HasMaxLength(2).IsUnicode(false).IsRequired();
            entity.Property(b => b.Source).HasMaxLength(32).IsUnicode(false).IsRequired();
            entity.Property(b => b.AccessToken).HasMaxLength(32).IsUnicode(false).IsRequired();
            entity.Property(b => b.PaymentMethod).HasMaxLength(32).IsUnicode(false);
            entity.Property(b => b.PaymentReference).HasMaxLength(100);
            entity.Property(b => b.CreatedUtc).HasColumnType("datetime2");
            entity.Property(b => b.UpdatedUtc).HasColumnType("datetime2");
            entity.HasMany(b => b.Items).WithOne(i => i.Booking).HasForeignKey(i => i.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(b => b.History).WithOne(h => h.Booking).HasForeignKey(h => h.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BookingItem>(entity =>
        {
            entity.ToTable("BookingItems", table =>
            {
                table.HasCheckConstraint("CK_BookingItems_Quantity", "[Quantity] > 0");
                table.HasCheckConstraint("CK_BookingItems_UnitPrice", "[UnitPrice] >= 0");
            });
            entity.HasIndex(i => i.TicketTierId);
            entity.Property(i => i.TierNameVi).HasMaxLength(TicketTier.NameLimit).IsRequired();
            entity.Property(i => i.TierNameEn).HasMaxLength(TicketTier.NameLimit).IsRequired();
            entity.Property(i => i.UnitPrice).HasColumnType("bigint");
            // Hạng đã có đơn thì không xóa được (chỉ ngừng dùng).
            entity.HasOne(i => i.TicketTier).WithMany().HasForeignKey(i => i.TicketTierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BookingEvent>(entity =>
        {
            entity.ToTable("BookingEvents");
            entity.HasIndex(e => new { e.BookingId, e.CreatedUtc });
            entity.Property(e => e.FromStatus).HasConversion<string>().HasMaxLength(16).IsUnicode(false);
            entity.Property(e => e.ToStatus).HasConversion<string>().HasMaxLength(16).IsUnicode(false);
            entity.Property(e => e.Actor).HasMaxLength(BookingEvent.ActorLimit).IsRequired();
            entity.Property(e => e.Note).HasMaxLength(Booking.NoteLimit);
            entity.Property(e => e.CreatedUtc).HasColumnType("datetime2");
        });

        // Bảng do Umbraco migration tạo (Phase 7): ánh xạ để dùng, không để EF tạo hay sửa.
        modelBuilder.Entity<EmailOutboxRow>(entity =>
        {
            entity.ToTable(EmailOutboxRow.TableName, "dbo", table => table.ExcludeFromMigrations());
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(r => r.Kind).HasColumnName("kind").HasMaxLength(32);
            entity.Property(r => r.Reference).HasColumnName("reference");
            entity.Property(r => r.Recipients).HasColumnName("recipients").HasMaxLength(2000);
            entity.Property(r => r.ReplyTo).HasColumnName("replyTo").HasMaxLength(Booking.EmailLimit);
            entity.Property(r => r.Subject).HasColumnName("subject").HasMaxLength(300);
            entity.Property(r => r.Body).HasColumnName("body");
            entity.Property(r => r.Html).HasColumnName("html");
            entity.Property(r => r.Status).HasColumnName("status");
            entity.Property(r => r.CreatedUtc).HasColumnName("createdUtc").HasColumnType("datetime2");
            entity.Property(r => r.Attempts).HasColumnName("attempts");
            entity.Property(r => r.NextAttemptUtc).HasColumnName("nextAttemptUtc").HasColumnType("datetime2");
            entity.Property(r => r.LockedUntilUtc).HasColumnName("lockedUntilUtc").HasColumnType("datetime2");
            entity.Property(r => r.ErrorCode).HasColumnName("errorCode").HasMaxLength(100);
            entity.Property(r => r.SentUtc).HasColumnName("sentUtc").HasColumnType("datetime2");
        });
    }
}
