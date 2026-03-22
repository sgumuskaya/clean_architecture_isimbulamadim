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
    public class NameCommentConfiguration : IEntityTypeConfiguration<NameComment>
    {
        public void Configure(EntityTypeBuilder<NameComment> builder)
        {
            builder.HasKey(s => s.Id);
            //builder.HasOne(e => e.Name)
            // .WithMany(n => n.Comments)
            // .HasForeignKey(e => e.NameId);
        }
    }
}
