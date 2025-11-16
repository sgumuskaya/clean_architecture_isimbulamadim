using Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Config
{
    public class VenueConfiguration : IEntityTypeConfiguration<Venue>
    {
        public void Configure(EntityTypeBuilder<Venue> builder)
        {
            builder.HasKey(s => s.Id);

            //builder.Property(x => x.VenueName).IsRequired();
            //builder.Property(x => x.VenueDesc).IsRequired();
            builder.HasOne(x => x.County);


       
      
            //builder.HasOne(x => x.Role);

            //builder.HasOne(x => x.Keywords)
            //    ;
            //builder.HasOne(x => x.Keywords).WithOne(ne => ne.user);
        }
    }
}
