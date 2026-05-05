using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Beerbnb.BreweryOperations.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class Initial_Create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "brewery_operations");

            migrationBuilder.CreateTable(
                name: "beers",
                schema: "brewery_operations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    style = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    origin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    brewery = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    abv = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ibu = table.Column<int>(type: "int", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_beers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "breweries",
                schema: "brewery_operations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    site_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    tasting_room_open_hour = table.Column<int>(type: "int", nullable: false),
                    tasting_room_open_minute = table.Column<int>(type: "int", nullable: false),
                    tasting_room_close_hour = table.Column<int>(type: "int", nullable: false),
                    tasting_room_close_minute = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_breweries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inbox_message_consumers",
                schema: "brewery_operations",
                columns: table => new
                {
                    inbox_message_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inbox_message_consumers", x => new { x.inbox_message_id, x.name });
                });

            migrationBuilder.CreateTable(
                name: "inbox_messages",
                schema: "brewery_operations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    correlation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    conversation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    content = table.Column<string>(type: "nvarchar(max)", maxLength: 2000, nullable: false),
                    occurred_on_utc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    processed_on_utc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    error = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inbox_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "outbox_message_consumers",
                schema: "brewery_operations",
                columns: table => new
                {
                    outbox_message_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox_message_consumers", x => new { x.outbox_message_id, x.name });
                });

            migrationBuilder.CreateTable(
                name: "outbox_messages",
                schema: "brewery_operations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    content = table.Column<string>(type: "nvarchar(max)", maxLength: 2000, nullable: false),
                    occurred_on_utc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    processed_on_utc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    error = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "beer_offering",
                schema: "brewery_operations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    brewery_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    beer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    pour_size = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PourPrice_Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PourPrice_Currency = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_beer_offering", x => x.id);
                    table.ForeignKey(
                        name: "fk_beer_offering_beers_beer_id",
                        column: x => x.beer_id,
                        principalSchema: "brewery_operations",
                        principalTable: "beers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_beer_offering_breweries_brewery_id",
                        column: x => x.brewery_id,
                        principalSchema: "brewery_operations",
                        principalTable: "breweries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_beer_offering_beer_id",
                schema: "brewery_operations",
                table: "beer_offering",
                column: "beer_id");

            migrationBuilder.CreateIndex(
                name: "ix_beer_offering_brewery_id",
                schema: "brewery_operations",
                table: "beer_offering",
                column: "brewery_id");

            migrationBuilder.CreateIndex(
                name: "ix_breweries_site_id",
                schema: "brewery_operations",
                table: "breweries",
                column: "site_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "beer_offering",
                schema: "brewery_operations");

            migrationBuilder.DropTable(
                name: "inbox_message_consumers",
                schema: "brewery_operations");

            migrationBuilder.DropTable(
                name: "inbox_messages",
                schema: "brewery_operations");

            migrationBuilder.DropTable(
                name: "outbox_message_consumers",
                schema: "brewery_operations");

            migrationBuilder.DropTable(
                name: "outbox_messages",
                schema: "brewery_operations");

            migrationBuilder.DropTable(
                name: "beers",
                schema: "brewery_operations");

            migrationBuilder.DropTable(
                name: "breweries",
                schema: "brewery_operations");
        }
    }
}
