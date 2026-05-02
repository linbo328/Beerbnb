using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Beerbnb.Notification.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class Add_Notification_Audit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "notifications",
                schema: "notification",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    integration_event_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    reservation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    notification_type = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    details = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notifications", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_notifications_integration_event_id",
                schema: "notification",
                table: "notifications",
                column: "integration_event_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_notifications_reservation_id_notification_type",
                schema: "notification",
                table: "notifications",
                columns: new[] { "reservation_id", "notification_type" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "notifications",
                schema: "notification");
        }
    }
}
