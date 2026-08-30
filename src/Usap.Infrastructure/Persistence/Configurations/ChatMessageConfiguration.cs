using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Usap.Domain.Chats;

namespace Usap.Infrastructure.Persistence.Configurations;

internal sealed class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable("chat_messages");

        builder.HasKey(message => message.Id);

        builder.Property(message => message.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(message => message.MatchSessionId)
            .HasColumnName("match_session_id");

        builder.Property(message => message.SenderId)
            .HasColumnName("sender_id");

        builder.Property(message => message.Content)
            .HasColumnName("content")
            .HasMaxLength(ChatMessage.MaxContentLength)
            .IsRequired();

        builder.Property(message => message.CreatedAt)
            .HasColumnName("created_at");

        builder.HasIndex(message => new { message.MatchSessionId, message.CreatedAt });
    }
}
