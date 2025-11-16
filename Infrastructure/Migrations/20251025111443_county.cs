using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class county : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_county_CountyParentId",
                table: "county",
                column: "CountyParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_county_county_CountyParentId",
                table: "county",
                column: "CountyParentId",
                principalTable: "county",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_county_county_CountyParentId",
                table: "county");

            migrationBuilder.DropIndex(
                name: "IX_county_CountyParentId",
                table: "county");
        }
    }
}
