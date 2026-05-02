using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Beerbnb.Reservation.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class Add_Inbox_Correlation_Metadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "conversation_id",
                schema: "reservations",
                table: "inbox_messages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "correlation_id",
                schema: "reservations",
                table: "inbox_messages",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "conversation_id",
                schema: "reservations",
                table: "inbox_messages");

            migrationBuilder.DropColumn(
                name: "correlation_id",
                schema: "reservations",
                table: "inbox_messages");
        }
    }
}
