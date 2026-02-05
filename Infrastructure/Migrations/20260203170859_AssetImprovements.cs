using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AssetImprovements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_asset_CategoryId",
                table: "asset",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_asset_category_CategoryId",
                table: "asset",
                column: "CategoryId",
                principalTable: "category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_asset_category_CategoryId",
                table: "asset");

            migrationBuilder.DropIndex(
                name: "IX_asset_CategoryId",
                table: "asset");
        }
    }
}
