using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExcludePreviousRaffleWinners : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RaffleWinner",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberUserId = table.Column<int>(type: "int", nullable: false),
                    DrawnAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaffleWinner", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaffleWinner_MemberUser_MemberUserId",
                        column: x => x.MemberUserId,
                        principalTable: "MemberUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RaffleWinner_DrawnAt",
                table: "RaffleWinner",
                column: "DrawnAt");

            migrationBuilder.CreateIndex(
                name: "IX_RaffleWinner_MemberUserId",
                table: "RaffleWinner",
                column: "MemberUserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RaffleWinner");
        }
    }
}
