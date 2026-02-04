using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UsapV2.Shared.Migrations
{
    /// <inheritdoc />
    public partial class Add_Avatar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "avatarId",
                table: "users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "avatar_id",
                table: "users",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Avatar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: true),
                    avatar = table.Column<string>(type: "text", nullable: true),
                    gradient_start = table.Column<string>(type: "text", nullable: true),
                    gradient_end = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avatar", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Avatar",
                columns: new[] { "Id", "avatar", "gradient_end", "gradient_start", "name" },
                values: new object[,]
                {
                    { 1, "🦊", "#ec4899", "#f97316", "Mystery Fox" },
                    { 2, "⭐", "#6366f1", "#8b5cf6", "Silent Star" },
                    { 3, "🐱", "#f43f5e", "#ec4899", "Brave Cat" },
                    { 4, "🐺", "#3b82f6", "#06b6d4", "Shadow Wolf" },
                    { 5, "🐼", "#14b8a6", "#10b981", "Gentle Panda" },
                    { 6, "🦅", "#f97316", "#f59e0b", "Wild Hawk" },
                    { 7, "🐻", "#ec4899", "#a855f7", "Chill Bear" },
                    { 8, "🐰", "#f97316", "#f43f5e", "Quick Bunny" },
                    { 9, "🐧", "#06b6d4", "#38bdf8", "Frost Penguin" },
                    { 10, "🐉", "#f97316", "#ef4444", "Ember Dragon" }
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_users_Avatar_avatarId",
                table: "users");

            migrationBuilder.DropTable(
                name: "Avatar");

            migrationBuilder.DropIndex(
                name: "IX_users_avatarId",
                table: "users");

            migrationBuilder.DropColumn(
                name: "avatarId",
                table: "users");

            migrationBuilder.DropColumn(
                name: "avatar_id",
                table: "users");
        }
    }
}
