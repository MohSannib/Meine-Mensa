using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeineMensa.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBlockedItemStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "BlockedItems");

            migrationBuilder.DropColumn(
                name: "ItemType",
                table: "BlockedItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "BlockedItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ItemType",
                table: "BlockedItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
