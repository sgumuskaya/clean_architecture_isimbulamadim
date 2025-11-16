using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class county2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_county_translation_county_CountyId1",
                table: "county_translation");

            migrationBuilder.DropIndex(
                name: "IX_county_translation_CountyId1",
                table: "county_translation");

            migrationBuilder.DropColumn(
                name: "CountyId1",
                table: "county_translation");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CountyId1",
                table: "county_translation",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_county_translation_CountyId1",
                table: "county_translation",
                column: "CountyId1");

            migrationBuilder.AddForeignKey(
                name: "FK_county_translation_county_CountyId1",
                table: "county_translation",
                column: "CountyId1",
                principalTable: "county",
                principalColumn: "Id");
        }
    }
}
