using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeineMensa.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentQuantityToInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CurrentQuantity",
                table: "Inventories",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentQuantity",
                table: "Inventories");
        }
    }
}
