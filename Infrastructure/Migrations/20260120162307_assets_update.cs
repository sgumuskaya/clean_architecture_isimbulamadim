using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class assets_update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssetGuid",
                table: "book_asset");

            migrationBuilder.DropColumn(
                name: "BookId",
                table: "book_asset");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "book_asset");

            migrationBuilder.DropColumn(
                name: "ClassRoomId",
                table: "book_asset");

            migrationBuilder.RenameColumn(
                name: "IpAddress",
                table: "book_asset",
                newName: "topPosition");

            migrationBuilder.RenameColumn(
                name: "AssetTitle",
                table: "book_asset",
                newName: "leftPosition");

            migrationBuilder.AddColumn<int>(
                name: "AssetId",
                table: "book_asset",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BookPageId",
                table: "book_asset",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "height",
                table: "book_asset",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "rotate",
                table: "book_asset",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "width",
                table: "book_asset",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.CreateIndex(
                name: "IX_asset_BookId",
                table: "asset",
                column: "BookId");

            migrationBuilder.AddForeignKey(
                name: "FK_asset_book_BookId",
                table: "asset",
                column: "BookId",
                principalTable: "book",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_asset_book_BookId",
                table: "asset");

            migrationBuilder.DropIndex(
                name: "IX_asset_BookId",
                table: "asset");

            migrationBuilder.DropColumn(
                name: "AssetId",
                table: "book_asset");

            migrationBuilder.DropColumn(
                name: "BookPageId",
                table: "book_asset");

            migrationBuilder.DropColumn(
                name: "height",
                table: "book_asset");

            migrationBuilder.DropColumn(
                name: "rotate",
                table: "book_asset");

            migrationBuilder.DropColumn(
                name: "width",
                table: "book_asset");

            migrationBuilder.RenameColumn(
                name: "topPosition",
                table: "book_asset",
                newName: "IpAddress");

            migrationBuilder.RenameColumn(
                name: "leftPosition",
                table: "book_asset",
                newName: "AssetTitle");

            migrationBuilder.AddColumn<string>(
                name: "AssetGuid",
                table: "book_asset",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "BookId",
                table: "book_asset",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "book_asset",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ClassRoomId",
                table: "book_asset",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
