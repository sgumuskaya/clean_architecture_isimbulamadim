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
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasKey(s => s.Id);

            //builder.Property(x => x.EventName).IsRequired();
            //builder.Property(x => x.EventShortDesc).IsRequired();
            builder.HasOne(e => e.Venue)
            .WithMany()
            .HasForeignKey(e => e.VenueId);

            builder.HasOne(e => e.Artist)
            .WithMany()
            .HasForeignKey(e => e.ArtistId);

            builder.HasMany(e => e.Translations)
            .WithOne(ne => ne.Event)
            .HasForeignKey(e => e.EventId);


            //builder.HasOne(x=> x.Venue)
            //    .WithMany(x=> x.Events)
            //    .HasForeignKey(x=>x.VenueId);

            //builder.HasOne(x => x.Venue)

            //    .HasForeignKey(e => e.Ven);
            //builder.HasOne(x => x.Role);

            //builder.HasOne(x => x.Keywords)
            //    ;
            //builder.HasOne(x => x.Keywords).WithOne(ne => ne.user);
        }
    }
}
