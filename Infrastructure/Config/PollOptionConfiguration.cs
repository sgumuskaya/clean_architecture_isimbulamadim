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
    public class PollOptionConfiguration : IEntityTypeConfiguration<PollOption>
    {
        public void Configure(EntityTypeBuilder<PollOption> builder)
        {
            builder.HasKey(s => s.Id);
            builder.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId);
            //builder.HasMany(e => e.Votes)
            //    .WithOne(ne => ne.PollOption)
            //    .HasForeignKey(ne => ne.PollOptionId);

            builder.HasOne(e => e.Name)
                .WithMany()
                .HasForeignKey(e => e.NameId);
        }
    }
}
