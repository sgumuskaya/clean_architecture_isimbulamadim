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
    public class AssetConfiguration : IEntityTypeConfiguration<Asset>
    {
        public void Configure(EntityTypeBuilder<Asset> builder)
        {
            builder.HasKey(s => s.Id);
            builder.HasOne(e => e.Category)
         .WithMany()
         .HasForeignKey(e => e.CategoryId);
            builder.HasOne(e => e.Book)
         .WithMany()
         .HasForeignKey(e => e.BookId);

        }
    }
}
