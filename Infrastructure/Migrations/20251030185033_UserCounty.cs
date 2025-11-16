using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserCounty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CountyId",
                table: "user",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_CountyId",
                table: "user",
                column: "CountyId");

            migrationBuilder.AddForeignKey(
                name: "FK_user_county_CountyId",
                table: "user",
                column: "CountyId",
                principalTable: "county",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_county_CountyId",
                table: "user");

            migrationBuilder.DropIndex(
                name: "IX_user_CountyId",
                table: "user");

            migrationBuilder.DropColumn(
                name: "CountyId",
                table: "user");
        }
    }
}
