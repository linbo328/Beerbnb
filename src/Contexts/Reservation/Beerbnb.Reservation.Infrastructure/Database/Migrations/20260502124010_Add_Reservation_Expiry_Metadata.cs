using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Beerbnb.Reservation.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class Add_Reservation_Expiry_Metadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "created_on_utc",
                schema: "reservations",
                table: "reservations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_on_utc",
                schema: "reservations",
                table: "reservations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_on_utc",
                schema: "reservations",
                table: "reservations");

            migrationBuilder.DropColumn(
                name: "updated_on_utc",
                schema: "reservations",
                table: "reservations");
        }
    }
}
