using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Washup.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLaundryConditionImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AfterWashImage",
                table: "Order",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BeforeWashImage",
                table: "Order",
                type: "TEXT",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AfterWashImage",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "BeforeWashImage",
                table: "Order");
        }
    }
}
