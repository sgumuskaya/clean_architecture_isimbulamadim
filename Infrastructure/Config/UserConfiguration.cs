using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.HasIndex(u => u.Email)
            .IsUnique();
        builder.Property(u => u.Email)
            .IsRequired();

        builder.HasOne(e => e.County)
            .WithMany()
            .HasForeignKey(e => e.CountyId);

        builder.HasMany(e => e.PublishedNewsletterEmails)
            .WithOne(ne => ne.Publisher)
            .HasForeignKey(e => e.PublisherId);

        builder.HasMany(u => u.ReceivedNewsletterEmails)
            .WithOne(ne => ne.UserRecipient)
            .HasForeignKey(e => e.UserRecipientId);

    }
}