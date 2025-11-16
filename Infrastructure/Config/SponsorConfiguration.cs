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
    public class SponsorConfiguration : IEntityTypeConfiguration<Sponsor>
    {
        public void Configure(EntityTypeBuilder<Sponsor> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(x => x.SponsorType).IsRequired();
            //builder.Property(x => x.SponsorDesc).IsRequired();
            builder.HasOne(x => x.County);




            //builder.HasOne(x => x.Role);

            //builder.HasOne(x => x.Keywords)
            //    ;
            //builder.HasOne(x => x.Keywords).WithOne(ne => ne.user);
        }
    }
}
