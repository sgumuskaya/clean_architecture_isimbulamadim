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
    public class VoteSelectionConfiguration : IEntityTypeConfiguration<VoteSelection>
    {
        public void Configure(EntityTypeBuilder<VoteSelection> builder)
        {
            builder.HasKey(s => s.Id);

            //builder.HasMany(e => e.Selections)
            //.WithOne(ne => ne.Vote)
            //.HasForeignKey(ne => ne.VoteId);


            builder.HasOne(e => e.PollOption)
         .WithMany()
         .HasForeignKey(e => e.PollOptionId);
            //   builder.HasOne(e => e.Book)
            //.WithMany()
            //.HasForeignKey(e => e.BookId);

        }
    }
}
