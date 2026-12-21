using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RedRiver.Entertainment.Ticketing.Migrations;

/// <inheritdoc />
public partial class InitialTicketing : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "ticketing");

        migrationBuilder.CreateTable(
            name: "TicketEvents",
            schema: "ticketing",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContentKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SalesEnabled = table.Column<bool>(type: "bit", nullable: false),
                OpenFromUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                CloseAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                MaxPerBooking = table.Column<int>(type: "int", nullable: false),
                PaymentNoteVi = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                PaymentNoteEn = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketEvents", x => x.Id);
                table.CheckConstraint("CK_TicketEvents_MaxPerBooking", "[MaxPerBooking] BETWEEN 1 AND 100");
            });

        migrationBuilder.CreateTable(
            name: "Bookings",
            schema: "ticketing",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                TicketEventId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                Total = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: false),
                Culture = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: false),
                Source = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                SubmissionKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AccessToken = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                PaymentMethod = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: true),
                PaymentReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bookings", x => x.Id);
                table.CheckConstraint("CK_Bookings_Total", "[Total] >= 0");
                table.ForeignKey(
                    name: "FK_Bookings_TicketEvents_TicketEventId",
                    column: x => x.TicketEventId,
                    principalSchema: "ticketing",
                    principalTable: "TicketEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "TicketTiers",
            schema: "ticketing",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TicketEventId = table.Column<int>(type: "int", nullable: false),
                NameVi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                DescriptionVi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                DescriptionEn = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                Price = table.Column<long>(type: "bigint", nullable: false),
                Capacity = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketTiers", x => x.Id);
                table.CheckConstraint("CK_TicketTiers_Capacity", "[Capacity] >= 0");
                table.CheckConstraint("CK_TicketTiers_Price", "[Price] >= 0");
                table.ForeignKey(
                    name: "FK_TicketTiers_TicketEvents_TicketEventId",
                    column: x => x.TicketEventId,
                    principalSchema: "ticketing",
                    principalTable: "TicketEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "BookingEvents",
            schema: "ticketing",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BookingId = table.Column<int>(type: "int", nullable: false),
                FromStatus = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: true),
                ToStatus = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: false),
                Actor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookingEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_BookingEvents_Bookings_BookingId",
                    column: x => x.BookingId,
                    principalSchema: "ticketing",
                    principalTable: "Bookings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BookingItems",
            schema: "ticketing",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BookingId = table.Column<int>(type: "int", nullable: false),
                TicketTierId = table.Column<int>(type: "int", nullable: false),
                TierNameVi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                TierNameEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookingItems", x => x.Id);
                table.CheckConstraint("CK_BookingItems_Quantity", "[Quantity] > 0");
                table.CheckConstraint("CK_BookingItems_UnitPrice", "[UnitPrice] >= 0");
                table.ForeignKey(
                    name: "FK_BookingItems_Bookings_BookingId",
                    column: x => x.BookingId,
                    principalSchema: "ticketing",
                    principalTable: "Bookings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BookingItems_TicketTiers_TicketTierId",
                    column: x => x.TicketTierId,
                    principalSchema: "ticketing",
                    principalTable: "TicketTiers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BookingEvents_BookingId_CreatedUtc",
            schema: "ticketing",
            table: "BookingEvents",
            columns: new[] { "BookingId", "CreatedUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_BookingItems_BookingId",
            schema: "ticketing",
            table: "BookingItems",
            column: "BookingId");

        migrationBuilder.CreateIndex(
            name: "IX_BookingItems_TicketTierId",
            schema: "ticketing",
            table: "BookingItems",
            column: "TicketTierId");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_Code",
            schema: "ticketing",
            table: "Bookings",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_SubmissionKey",
            schema: "ticketing",
            table: "Bookings",
            column: "SubmissionKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_TicketEventId_Status_CreatedUtc",
            schema: "ticketing",
            table: "Bookings",
            columns: new[] { "TicketEventId", "Status", "CreatedUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_TicketEvents_ContentKey",
            schema: "ticketing",
            table: "TicketEvents",
            column: "ContentKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TicketTiers_TicketEventId_SortOrder",
            schema: "ticketing",
            table: "TicketTiers",
            columns: new[] { "TicketEventId", "SortOrder" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BookingEvents",
            schema: "ticketing");

        migrationBuilder.DropTable(
            name: "BookingItems",
            schema: "ticketing");

        migrationBuilder.DropTable(
            name: "Bookings",
            schema: "ticketing");

        migrationBuilder.DropTable(
            name: "TicketTiers",
            schema: "ticketing");

        migrationBuilder.DropTable(
            name: "TicketEvents",
            schema: "ticketing");
    }
}
