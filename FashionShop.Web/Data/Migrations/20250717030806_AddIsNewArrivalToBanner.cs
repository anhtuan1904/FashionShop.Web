using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FashionShop.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsNewArrivalToBanner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "Banners",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsNewArrival",
                table: "Banners",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "Banners");

            migrationBuilder.DropColumn(
                name: "IsNewArrival",
                table: "Banners");
        }
    }
}
