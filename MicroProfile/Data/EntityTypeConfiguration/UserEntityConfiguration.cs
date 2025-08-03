namespace MicroProfile.Data.EntityTypeConfiguration;

using MicroProfile.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Property(e => e.Id);
        builder.Property(e => e.Username).HasMaxLength(128).IsRequired();
        builder.Property(e => e.HashedPassword).HasMaxLength(256).IsRequired();
        builder.Property(e => e.RefreshToken).HasMaxLength(256);
        builder.Property(e => e.RefreshTokenExpiration);

        builder.HasKey(e => e.Id);

        builder.HasIndex(e => e.Username).IsUnique();
    }
}
