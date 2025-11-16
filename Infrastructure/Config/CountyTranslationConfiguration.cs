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
    public class CountyTranslationConfiguration : IEntityTypeConfiguration<CountyTranslation>
    {
        public void Configure(EntityTypeBuilder<CountyTranslation> builder)
        {
            builder.HasKey(s => s.Id);
            //builder.HasOne(e => e.County)
            //.WithMany()
            //.HasForeignKey(e => e.CountyId);

        }
    }
}
