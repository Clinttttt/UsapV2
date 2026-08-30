using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Usap.Domain.Users;

namespace Usap.Infrastructure.Persistence.Configurations;

internal sealed class AvatarConfiguration : IEntityTypeConfiguration<Avatar>
{
    public void Configure(EntityTypeBuilder<Avatar> builder)
    {
        builder.ToTable("avatars");

        builder.HasKey(avatar => avatar.Id);

        builder.Property(avatar => avatar.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(avatar => avatar.Name)
            .HasColumnName("name")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(avatar => avatar.Symbol)
            .HasColumnName("symbol")
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(avatar => avatar.GradientStart)
            .HasColumnName("gradient_start")
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(avatar => avatar.GradientEnd)
            .HasColumnName("gradient_end")
            .HasMaxLength(16)
            .IsRequired();

        builder.HasData(AvatarCatalog.All);
    }
}
