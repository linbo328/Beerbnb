using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Beerbnb.Identity.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class Add_Is_Bnb_Owner_Flag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_bnb_owner",
                schema: "users",
                table: "users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_bnb_owner",
                schema: "users",
                table: "users");
        }
    }
}
