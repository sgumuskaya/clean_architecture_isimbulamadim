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
    public class VenueTranslationConfiguration : IEntityTypeConfiguration<VenueTranslation>
    {
        public void Configure(EntityTypeBuilder<VenueTranslation> builder)
        {
            builder.HasKey(s => s.Id);
            builder.HasOne(e => e.Venue)
            .WithMany()
            .HasForeignKey(e => e.VenueId);

        }
    }
}
