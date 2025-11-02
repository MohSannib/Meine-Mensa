using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeineMensa.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBarcodeRecordsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BarcodeImagePath",
                table: "BarcodeRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BarcodeImagePath",
                table: "BarcodeRecords");
        }
    }
}
