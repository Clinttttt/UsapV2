using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UsapV2.Shared.Migrations
{
    /// <inheritdoc />
    public partial class Connection_Profile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "anonymous_profileId",
                table: "match_sessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "avatarId",
                table: "match_sessions",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_match_sessions_anonymous_profileId",
                table: "match_sessions",
                column: "anonymous_profileId");

            migrationBuilder.CreateIndex(
                name: "IX_match_sessions_avatarId",
                table: "match_sessions",
                column: "avatarId");

            migrationBuilder.AddForeignKey(
                name: "FK_match_sessions_Avatar_avatarId",
                table: "match_sessions",
                column: "avatarId",
                principalTable: "Avatar",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_match_sessions_users_anonymous_profileId",
                table: "match_sessions",
                column: "anonymous_profileId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_match_sessions_Avatar_avatarId",
                table: "match_sessions");

            migrationBuilder.DropForeignKey(
                name: "FK_match_sessions_users_anonymous_profileId",
                table: "match_sessions");

            migrationBuilder.DropIndex(
                name: "IX_match_sessions_anonymous_profileId",
                table: "match_sessions");

            migrationBuilder.DropIndex(
                name: "IX_match_sessions_avatarId",
                table: "match_sessions");

            migrationBuilder.DropColumn(
                name: "anonymous_profileId",
                table: "match_sessions");

            migrationBuilder.DropColumn(
                name: "avatarId",
                table: "match_sessions");
        }
    }
}
