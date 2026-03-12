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
    public class NameConfiguration : IEntityTypeConfiguration<Name>
    {
        public void Configure(EntityTypeBuilder<Name> builder)
        {
            builder.HasKey(s => s.Id);

            builder.HasMany(e => e.FamousPersons)
            .WithOne(ne => ne.Name)
            .HasForeignKey(ne => ne.NameId);
            builder.HasMany(e => e.Comments)
            .WithOne(ne => ne.Name)
            .HasForeignKey(ne => ne.NameId);

            //   builder.HasOne(e => e.Category)
            //.WithMany()
            //.HasForeignKey(e => e.CategoryId);
            //   builder.HasOne(e => e.Book)
            //.WithMany()
            //.HasForeignKey(e => e.BookId);

        }
    }
}
