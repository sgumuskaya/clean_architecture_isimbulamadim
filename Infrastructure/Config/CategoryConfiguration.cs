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
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(s => s.Id);
            builder.HasOne(e => e.CategoryParent)
            .WithMany()
            .HasForeignKey(e => e.CategoryParentId);

            builder.HasMany(e => e.Translations)
            .WithOne(ne => ne.Category)
            .HasForeignKey(ne => ne.CategoryId);
        }
    }
}
