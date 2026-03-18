using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class vote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_vote_poll_option_PollOptionId",
                table: "vote");

            migrationBuilder.AlterColumn<Guid>(
                name: "PollOptionId",
                table: "vote",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "vote",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "PollId",
                table: "vote",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "vote_selection",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VoteId = table.Column<Guid>(type: "uuid", nullable: false),
                    PollOptionId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    IpAddress = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vote_selection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_vote_selection_poll_option_PollOptionId",
                        column: x => x.PollOptionId,
                        principalTable: "poll_option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_vote_selection_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_vote_selection_vote_VoteId",
                        column: x => x.VoteId,
                        principalTable: "vote",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_vote_PollId",
                table: "vote",
                column: "PollId");

            migrationBuilder.CreateIndex(
                name: "IX_vote_selection_PollOptionId",
                table: "vote_selection",
                column: "PollOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_vote_selection_UserId",
                table: "vote_selection",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_vote_selection_VoteId",
                table: "vote_selection",
                column: "VoteId");

            migrationBuilder.AddForeignKey(
                name: "FK_vote_poll_PollId",
                table: "vote",
                column: "PollId",
                principalTable: "poll",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_vote_poll_option_PollOptionId",
                table: "vote",
                column: "PollOptionId",
                principalTable: "poll_option",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_vote_poll_PollId",
                table: "vote");

            migrationBuilder.DropForeignKey(
                name: "FK_vote_poll_option_PollOptionId",
                table: "vote");

            migrationBuilder.DropTable(
                name: "vote_selection");

            migrationBuilder.DropIndex(
                name: "IX_vote_PollId",
                table: "vote");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "vote");

            migrationBuilder.DropColumn(
                name: "PollId",
                table: "vote");

            migrationBuilder.AlterColumn<Guid>(
                name: "PollOptionId",
                table: "vote",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_vote_poll_option_PollOptionId",
                table: "vote",
                column: "PollOptionId",
                principalTable: "poll_option",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
