using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class forgotpassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "forgotPasswordChangeDate",
                table: "user",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "forgotPasswordEmailSendDate",
                table: "user",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "forgotPasswordEmailVerifyCode",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "passwordChangeDate",
                table: "user",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "forgotPasswordChangeDate",
                table: "user");

            migrationBuilder.DropColumn(
                name: "forgotPasswordEmailSendDate",
                table: "user");

            migrationBuilder.DropColumn(
                name: "forgotPasswordEmailVerifyCode",
                table: "user");

            migrationBuilder.DropColumn(
                name: "passwordChangeDate",
                table: "user");
        }
    }
}
