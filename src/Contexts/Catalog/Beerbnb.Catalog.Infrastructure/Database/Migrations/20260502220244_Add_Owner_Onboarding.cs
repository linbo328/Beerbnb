using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Beerbnb.Catalog.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class Add_Owner_Onboarding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "owners",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    identity_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    display_name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_owners", x => x.id);
                });

            migrationBuilder.InsertData(
                schema: "catalog",
                table: "owners",
                columns: new[] { "id", "created_on_utc", "display_name", "email", "identity_user_id", "is_active", "updated_on_utc" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hearthline Host Team", "hosts+hearthline@beerbnb.local", new Guid("aaaaaaaa-0000-0000-0000-000000000001"), true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Blue Ridge Barrelhouse Hosts", "hosts+blueridge@beerbnb.local", new Guid("bbbbbbbb-0000-0000-0000-000000000001"), true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cascade Maltworks Hosts", "hosts+cascade@beerbnb.local", new Guid("cccccccc-0000-0000-0000-000000000001"), true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "ix_listings_host_id",
                schema: "catalog",
                table: "listings",
                column: "host_id");

            migrationBuilder.CreateIndex(
                name: "ix_owners_email",
                schema: "catalog",
                table: "owners",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_owners_identity_user_id",
                schema: "catalog",
                table: "owners",
                column: "identity_user_id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_listings_owners_host_id",
                schema: "catalog",
                table: "listings",
                column: "host_id",
                principalSchema: "catalog",
                principalTable: "owners",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_listings_owners_host_id",
                schema: "catalog",
                table: "listings");

            migrationBuilder.DropTable(
                name: "owners",
                schema: "catalog");

            migrationBuilder.DropIndex(
                name: "ix_listings_host_id",
                schema: "catalog",
                table: "listings");
        }
    }
}
