using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qrve.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductDetailsTables2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDissLiked",
                table: "ProductLikes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDissLiked",
                table: "ProductLikes",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
