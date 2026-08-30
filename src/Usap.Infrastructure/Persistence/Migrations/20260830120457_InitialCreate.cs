using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace Usap.Infrastructure.Persistence.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "avatars",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                symbol = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                gradient_start = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                gradient_end = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_avatars", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "anonymous_users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                avatar_id = table.Column<int>(type: "integer", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_anonymous_users", x => x.id);
                table.ForeignKey(
                    name: "FK_anonymous_users_avatars_avatar_id",
                    column: x => x.avatar_id,
                    principalTable: "avatars",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "match_sessions",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                initiator_id = table.Column<Guid>(type: "uuid", nullable: false),
                participant_id = table.Column<Guid>(type: "uuid", nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_match_sessions", x => x.id);
                table.ForeignKey(
                    name: "FK_match_sessions_anonymous_users_initiator_id",
                    column: x => x.initiator_id,
                    principalTable: "anonymous_users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_match_sessions_anonymous_users_participant_id",
                    column: x => x.participant_id,
                    principalTable: "anonymous_users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "chat_messages",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                match_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                sender_id = table.Column<Guid>(type: "uuid", nullable: false),
                content = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_chat_messages", x => x.id);
                table.ForeignKey(
                    name: "FK_chat_messages_match_sessions_match_session_id",
                    column: x => x.match_session_id,
                    principalTable: "match_sessions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "avatars",
            columns: new[] { "id", "gradient_end", "gradient_start", "name", "symbol" },
            values: new object[,]
            {
                { 1, "#ec4899", "#f97316", "Mystery Fox", "ðŸ¦Š" },
                { 2, "#6366f1", "#8b5cf6", "Silent Star", "â­" },
                { 3, "#f43f5e", "#ec4899", "Brave Cat", "ðŸ±" },
                { 4, "#3b82f6", "#06b6d4", "Shadow Wolf", "ðŸº" },
                { 5, "#14b8a6", "#10b981", "Gentle Panda", "ðŸ¼" },
                { 6, "#f97316", "#f59e0b", "Wild Hawk", "ðŸ¦…" },
                { 7, "#ec4899", "#a855f7", "Chill Bear", "ðŸ»" },
                { 8, "#f97316", "#f43f5e", "Quick Bunny", "ðŸ°" },
                { 9, "#06b6d4", "#38bdf8", "Frost Penguin", "ðŸ§" },
                { 10, "#f97316", "#ef4444", "Ember Dragon", "ðŸ‰" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_anonymous_users_avatar_id",
            table: "anonymous_users",
            column: "avatar_id");

        migrationBuilder.CreateIndex(
            name: "IX_chat_messages_match_session_id_created_at",
            table: "chat_messages",
            columns: new[] { "match_session_id", "created_at" });

        migrationBuilder.CreateIndex(
            name: "IX_match_sessions_initiator_id_participant_id",
            table: "match_sessions",
            columns: new[] { "initiator_id", "participant_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_match_sessions_participant_id",
            table: "match_sessions",
            column: "participant_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "chat_messages");

        migrationBuilder.DropTable(
            name: "match_sessions");

        migrationBuilder.DropTable(
            name: "anonymous_users");

        migrationBuilder.DropTable(
            name: "avatars");
    }
}
