using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Usap.Infrastructure.Persistence;

#nullable disable

namespace Usap.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260830120457_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "9.0.4")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("Usap.Domain.Chats.ChatMessage", b =>
            {
                b.Property<Guid>("Id")
                    .HasColumnType("uuid")
                    .HasColumnName("id");

                b.Property<string>("Content")
                    .IsRequired()
                    .HasMaxLength(2000)
                    .HasColumnType("character varying(2000)")
                    .HasColumnName("content");

                b.Property<DateTime>("CreatedAt")
                    .HasColumnType("timestamp with time zone")
                    .HasColumnName("created_at");

                b.Property<Guid>("MatchSessionId")
                    .HasColumnType("uuid")
                    .HasColumnName("match_session_id");

                b.Property<Guid>("SenderId")
                    .HasColumnType("uuid")
                    .HasColumnName("sender_id");

                b.HasKey("Id");

                b.HasIndex("MatchSessionId", "CreatedAt");

                b.ToTable("chat_messages", (string)null);
            });

        modelBuilder.Entity("Usap.Domain.Matching.MatchSession", b =>
            {
                b.Property<Guid>("Id")
                    .HasColumnType("uuid")
                    .HasColumnName("id");

                b.Property<Guid>("InitiatorId")
                    .HasColumnType("uuid")
                    .HasColumnName("initiator_id");

                b.Property<bool>("IsActive")
                    .HasColumnType("boolean")
                    .HasColumnName("is_active");

                b.Property<Guid>("ParticipantId")
                    .HasColumnType("uuid")
                    .HasColumnName("participant_id");

                b.Property<DateTime>("StartedAt")
                    .HasColumnType("timestamp with time zone")
                    .HasColumnName("started_at");

                b.HasKey("Id");

                b.HasIndex("ParticipantId");

                b.HasIndex("InitiatorId", "ParticipantId")
                    .IsUnique();

                b.ToTable("match_sessions", (string)null);
            });

        modelBuilder.Entity("Usap.Domain.Users.AnonymousUser", b =>
            {
                b.Property<Guid>("Id")
                    .HasColumnType("uuid")
                    .HasColumnName("id");

                b.Property<int>("AvatarId")
                    .HasColumnType("integer")
                    .HasColumnName("avatar_id");

                b.Property<DateTime>("CreatedAt")
                    .HasColumnType("timestamp with time zone")
                    .HasColumnName("created_at");

                b.HasKey("Id");

                b.HasIndex("AvatarId");

                b.ToTable("anonymous_users", (string)null);
            });

        modelBuilder.Entity("Usap.Domain.Users.Avatar", b =>
            {
                b.Property<int>("Id")
                    .HasColumnType("integer")
                    .HasColumnName("id");

                b.Property<string>("GradientEnd")
                    .IsRequired()
                    .HasMaxLength(16)
                    .HasColumnType("character varying(16)")
                    .HasColumnName("gradient_end");

                b.Property<string>("GradientStart")
                    .IsRequired()
                    .HasMaxLength(16)
                    .HasColumnType("character varying(16)")
                    .HasColumnName("gradient_start");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(60)
                    .HasColumnType("character varying(60)")
                    .HasColumnName("name");

                b.Property<string>("Symbol")
                    .IsRequired()
                    .HasMaxLength(16)
                    .HasColumnType("character varying(16)")
                    .HasColumnName("symbol");

                b.HasKey("Id");

                b.ToTable("avatars", (string)null);

                b.HasData(
                    new
                    {
                        Id = 1,
                        GradientEnd = "#ec4899",
                        GradientStart = "#f97316",
                        Name = "Mystery Fox",
                        Symbol = "ðŸ¦Š"
                    },
                    new
                    {
                        Id = 2,
                        GradientEnd = "#6366f1",
                        GradientStart = "#8b5cf6",
                        Name = "Silent Star",
                        Symbol = "â­"
                    },
                    new
                    {
                        Id = 3,
                        GradientEnd = "#f43f5e",
                        GradientStart = "#ec4899",
                        Name = "Brave Cat",
                        Symbol = "ðŸ±"
                    },
                    new
                    {
                        Id = 4,
                        GradientEnd = "#3b82f6",
                        GradientStart = "#06b6d4",
                        Name = "Shadow Wolf",
                        Symbol = "ðŸº"
                    },
                    new
                    {
                        Id = 5,
                        GradientEnd = "#14b8a6",
                        GradientStart = "#10b981",
                        Name = "Gentle Panda",
                        Symbol = "ðŸ¼"
                    },
                    new
                    {
                        Id = 6,
                        GradientEnd = "#f97316",
                        GradientStart = "#f59e0b",
                        Name = "Wild Hawk",
                        Symbol = "ðŸ¦…"
                    },
                    new
                    {
                        Id = 7,
                        GradientEnd = "#ec4899",
                        GradientStart = "#a855f7",
                        Name = "Chill Bear",
                        Symbol = "ðŸ»"
                    },
                    new
                    {
                        Id = 8,
                        GradientEnd = "#f97316",
                        GradientStart = "#f43f5e",
                        Name = "Quick Bunny",
                        Symbol = "ðŸ°"
                    },
                    new
                    {
                        Id = 9,
                        GradientEnd = "#06b6d4",
                        GradientStart = "#38bdf8",
                        Name = "Frost Penguin",
                        Symbol = "ðŸ§"
                    },
                    new
                    {
                        Id = 10,
                        GradientEnd = "#f97316",
                        GradientStart = "#ef4444",
                        Name = "Ember Dragon",
                        Symbol = "ðŸ‰"
                    });
            });

        modelBuilder.Entity("Usap.Domain.Chats.ChatMessage", b =>
            {
                b.HasOne("Usap.Domain.Matching.MatchSession", null)
                    .WithMany("Messages")
                    .HasForeignKey("MatchSessionId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

        modelBuilder.Entity("Usap.Domain.Matching.MatchSession", b =>
            {
                b.HasOne("Usap.Domain.Users.AnonymousUser", null)
                    .WithMany()
                    .HasForeignKey("InitiatorId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("Usap.Domain.Users.AnonymousUser", null)
                    .WithMany()
                    .HasForeignKey("ParticipantId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();
            });

        modelBuilder.Entity("Usap.Domain.Users.AnonymousUser", b =>
            {
                b.HasOne("Usap.Domain.Users.Avatar", "Avatar")
                    .WithMany()
                    .HasForeignKey("AvatarId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                b.Navigation("Avatar");
            });

        modelBuilder.Entity("Usap.Domain.Matching.MatchSession", b =>
            {
                b.Navigation("Messages");
            });
#pragma warning restore 612, 618
    }
}
