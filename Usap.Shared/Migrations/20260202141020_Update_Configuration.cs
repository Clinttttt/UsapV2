using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UsapV2.Shared.Migrations
{
    /// <inheritdoc />
    public partial class Update_Configuration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_users_Avatar_avatarId",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_avatarId",
                table: "users");

            migrationBuilder.DropColumn(
                name: "avatarId",
                table: "users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "avatarId",
                table: "users",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_avatarId",
                table: "users",
                column: "avatarId");

            migrationBuilder.AddForeignKey(
                name: "FK_users_Avatar_avatarId",
                table: "users",
                column: "avatarId",
                principalTable: "Avatar",
                principalColumn: "Id");
        }
    }
}
