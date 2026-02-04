using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UsapV2.Shared.Migrations
{
    /// <inheritdoc />
    public partial class Add_Avatar_Relationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_match_sessions_Avatar_avatarId",
                table: "match_sessions");

            migrationBuilder.DropIndex(
                name: "IX_match_sessions_avatarId",
                table: "match_sessions");

            migrationBuilder.DropColumn(
                name: "avatarId",
                table: "match_sessions");

            migrationBuilder.AddColumn<int>(
                name: "avatar_id",
                table: "match_sessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_match_sessions_avatar_id",
                table: "match_sessions",
                column: "avatar_id");

            migrationBuilder.AddForeignKey(
                name: "FK_match_sessions_Avatar_avatar_id",
                table: "match_sessions",
                column: "avatar_id",
                principalTable: "Avatar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_match_sessions_Avatar_avatar_id",
                table: "match_sessions");

            migrationBuilder.DropIndex(
                name: "IX_match_sessions_avatar_id",
                table: "match_sessions");

            migrationBuilder.DropColumn(
                name: "avatar_id",
                table: "match_sessions");

            migrationBuilder.AddColumn<int>(
                name: "avatarId",
                table: "match_sessions",
                type: "integer",
                nullable: true);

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
        }
    }
}
