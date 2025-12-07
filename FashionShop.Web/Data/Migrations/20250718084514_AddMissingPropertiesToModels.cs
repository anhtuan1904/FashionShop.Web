using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FashionShop.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingPropertiesToModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Các cột này đã được thêm thủ công vào cơ sở dữ liệu trước đó.
            // Do đó, chúng ta comment các dòng AddColumn để tránh lỗi "Column names must be unique".
            // EF Core sẽ chỉ ghi nhận migration này vào lịch sử mà không cố gắng thêm lại cột.

            // migrationBuilder.AddColumn<string>(
            //     name: "ImageUrl",
            //     table: "Products",
            //     type: "nvarchar(max)",
            //     nullable: true);

            // migrationBuilder.AddColumn<string>(
            //     name: "ProductLink",
            //     table: "Products",
            //     type: "nvarchar(max)",
            //     nullable: true);

            // migrationBuilder.AddColumn<int>(
            //     name: "DisplayOrder",
            //     table: "Categories",
            //     type: "int",
            //     nullable: true);

            // migrationBuilder.AddColumn<string>(
            //     name: "IconUrl",
            //     table: "Categories",
            //     type: "nvarchar(max)",
            //     nullable: true);

            // migrationBuilder.AddColumn<bool>(
            //     name: "IsActive",
            //     table: "Categories",
            //     type: "bit",
            //     nullable: false,
            //     defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Các lệnh DropColumn trong phương thức Down vẫn được giữ nguyên
            // để có thể hoàn tác migration nếu cần.
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ProductLink",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "IconUrl",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Categories");
        }
    }
}
