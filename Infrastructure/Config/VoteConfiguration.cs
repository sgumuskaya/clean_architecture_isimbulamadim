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
    public class VoteConfiguration : IEntityTypeConfiguration<Vote>
    {
        public void Configure(EntityTypeBuilder<Vote> builder)
        {
            builder.HasKey(s => s.Id);

            builder.HasMany(e => e.Selections)
            .WithOne(ne => ne.Vote)
            .HasForeignKey(ne => ne.VoteId);
            

            //   builder.HasOne(e => e.Category)
            //.WithMany()
            //.HasForeignKey(e => e.CategoryId);
            //   builder.HasOne(e => e.Book)
            //.WithMany()
            //.HasForeignKey(e => e.BookId);

        }
    }
}
