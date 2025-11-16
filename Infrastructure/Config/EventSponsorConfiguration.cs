using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;

namespace Infrastructure.Config
{
    public class EventSponsorConfiguration : IEntityTypeConfiguration<EventSponsor>
    {
        public void Configure(EntityTypeBuilder<EventSponsor> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(x => x.EventId).IsRequired();
            builder.Property(x => x.SponsorId).IsRequired();

            builder.HasOne(e => e.Sponsor)
            .WithMany()
            .HasForeignKey(e => e.SponsorId);
            builder.HasOne(e => e.Event)
            .WithMany()
            .HasForeignKey(e => e.EventId);

        }
    }
}
