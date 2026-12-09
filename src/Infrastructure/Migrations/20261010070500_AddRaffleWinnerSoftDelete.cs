using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRaffleWinnerSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Deleted",
                table: "RaffleWinner",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_RaffleWinner_MemberUserId_Deleted",
                table: "RaffleWinner",
                columns: new[] { "MemberUserId", "Deleted" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RaffleWinner_MemberUserId_Deleted",
                table: "RaffleWinner");

            migrationBuilder.DropColumn(
                name: "Deleted",
                table: "RaffleWinner");
        }
    }
}
