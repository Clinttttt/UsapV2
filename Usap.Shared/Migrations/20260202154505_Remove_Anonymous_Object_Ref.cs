using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UsapV2.Shared.Migrations
{
    /// <inheritdoc />
    public partial class Remove_Anonymous_Object_Ref : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_match_sessions_users_anonymous_profileId",
                table: "match_sessions");

            migrationBuilder.DropIndex(
                name: "IX_match_sessions_anonymous_profileId",
                table: "match_sessions");

            migrationBuilder.DropColumn(
                name: "anonymous_profileId",
                table: "match_sessions");

            migrationBuilder.AlterColumn<string>(
                name: "anonymous_id",
                table: "users",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "anonymous_id",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "anonymous_profileId",
                table: "match_sessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_match_sessions_anonymous_profileId",
                table: "match_sessions",
                column: "anonymous_profileId");

            migrationBuilder.AddForeignKey(
                name: "FK_match_sessions_users_anonymous_profileId",
                table: "match_sessions",
                column: "anonymous_profileId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
