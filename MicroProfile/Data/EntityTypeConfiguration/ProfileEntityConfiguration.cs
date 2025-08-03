namespace MicroProfile.Data.EntityTypeConfiguration;

using MicroProfile.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProfileEntityConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.ToTable("Profiles");

        builder.Property(e => e.Id);
        builder.Property(e => e.UserId);
        builder.Property(e => e.Name).HasMaxLength(128).IsRequired();
        builder.Property(e => e.Slug).HasMaxLength(256).IsRequired();
        builder.Property(e => e.Visibility);
        builder.Property(e => e.CreatedAt);
        builder.Property(e => e.UpdatedAt);

        builder.HasKey(e => e.Id);

        builder.HasIndex(e => e.Slug).IsUnique();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .IsRequired();
    }
}
