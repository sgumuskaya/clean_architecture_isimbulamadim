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
    public class NameVoteConfiguration : IEntityTypeConfiguration<NameVote>
    {
        public void Configure(EntityTypeBuilder<NameVote> builder)
        {
            builder.HasKey(s => s.Id);
            
            builder.HasOne(e => e.Name)
            .WithMany(n => n.Votes)
             .HasForeignKey(e => e.NameId);

            builder.HasIndex(e => new { e.NameId, e.UserId })
                .IsUnique()
                 .HasFilter("\"UserId\" IS NOT NULL");
            builder.HasIndex(e => new { e.NameId, e.VisitorKey})
                .IsUnique()
                 .HasFilter("\"VisitorKey\" IS NOT NULL");
        }
    }
}
