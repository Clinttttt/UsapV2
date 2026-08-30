using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Usap.Domain.Users;

namespace Usap.Infrastructure.Persistence.Configurations;

internal sealed class AnonymousUserConfiguration : IEntityTypeConfiguration<AnonymousUser>
{
    public void Configure(EntityTypeBuilder<AnonymousUser> builder)
    {
        builder.ToTable("anonymous_users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(user => user.AvatarId)
            .HasColumnName("avatar_id");

        builder.Property(user => user.CreatedAt)
            .HasColumnName("created_at");

        builder.HasOne(user => user.Avatar)
            .WithMany()
            .HasForeignKey(user => user.AvatarId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
