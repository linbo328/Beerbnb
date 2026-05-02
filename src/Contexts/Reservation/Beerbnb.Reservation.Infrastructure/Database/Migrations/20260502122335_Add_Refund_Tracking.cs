using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Beerbnb.Reservation.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class Add_Refund_Tracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "refunded_amount",
                schema: "reservations",
                table: "reservations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "refunded_on_utc",
                schema: "reservations",
                table: "reservations",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "refunded_amount",
                schema: "reservations",
                table: "reservations");

            migrationBuilder.DropColumn(
                name: "refunded_on_utc",
                schema: "reservations",
                table: "reservations");
        }
    }
}
