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
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(s => s.Id);
            builder.HasMany(e => e.Pages)
            .WithOne(ne => ne.Book)
            .HasForeignKey(e => e.BookId);
            builder.HasMany(e => e.Assets)
            .WithOne(ne => ne.Book)
            .HasForeignKey(e => e.BookId);
        }
    }
}
