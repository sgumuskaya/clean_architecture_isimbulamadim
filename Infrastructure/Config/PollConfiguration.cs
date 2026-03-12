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
    public class PollConfiguration : IEntityTypeConfiguration<Poll>
    {
        public void Configure(EntityTypeBuilder<Poll> builder)
        {
            builder.HasKey(s => s.Id);
            builder.HasOne(e => e.User)
             .WithMany()
             .HasForeignKey(e => e.UserId);
            builder.HasMany(e => e.PollOptions)
            .WithOne(ne => ne.Poll)
            .HasForeignKey(ne => ne.PollId);

        }
    }
}
