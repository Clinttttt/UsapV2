using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Usap.Domain.Matching;
using Usap.Domain.Users;

namespace Usap.Infrastructure.Persistence.Configurations;

internal sealed class MatchSessionConfiguration : IEntityTypeConfiguration<MatchSession>
{
    public void Configure(EntityTypeBuilder<MatchSession> builder)
    {
        builder.ToTable("match_sessions");

        builder.HasKey(match => match.Id);

        builder.Property(match => match.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(match => match.InitiatorId)
            .HasColumnName("initiator_id");

        builder.Property(match => match.ParticipantId)
            .HasColumnName("participant_id");

        builder.Property(match => match.IsActive)
            .HasColumnName("is_active");

        builder.Property(match => match.StartedAt)
            .HasColumnName("started_at");

        builder.HasIndex(match => new { match.InitiatorId, match.ParticipantId })
            .IsUnique();

        builder.HasOne<AnonymousUser>()
            .WithMany()
            .HasForeignKey(match => match.InitiatorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<AnonymousUser>()
            .WithMany()
            .HasForeignKey(match => match.ParticipantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(match => match.Messages)
            .WithOne()
            .HasForeignKey(message => message.MatchSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(match => match.Messages)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
