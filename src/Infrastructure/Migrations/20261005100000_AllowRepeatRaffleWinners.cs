using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

public partial class AllowRepeatRaffleWinners : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_RaffleWinner_MemberUserId",
            table: "RaffleWinner");

        migrationBuilder.CreateIndex(
            name: "IX_RaffleWinner_MemberUserId",
            table: "RaffleWinner",
            column: "MemberUserId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_RaffleWinner_MemberUserId",
            table: "RaffleWinner");

        migrationBuilder.CreateIndex(
            name: "IX_RaffleWinner_MemberUserId",
            table: "RaffleWinner",
            column: "MemberUserId",
            unique: true);
    }
}
