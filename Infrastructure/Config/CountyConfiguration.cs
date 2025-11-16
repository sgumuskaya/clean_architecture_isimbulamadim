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
    public class CountyConfiguration : IEntityTypeConfiguration<County>
    {
        public void Configure(EntityTypeBuilder<County> builder)
        {
            builder.HasKey(s => s.Id);

            builder.HasOne(u => u.CountyParent)
            .WithMany()
            .HasForeignKey(e => e.CountyParentId);

            builder.HasMany(u => u.Translations)
           .WithOne(ne => ne.County)
           .HasForeignKey(e => e.CountyId);
        }
    }
}
