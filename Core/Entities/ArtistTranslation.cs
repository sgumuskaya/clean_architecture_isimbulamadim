using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class ArtistTranslation : BaseEntity, IAggregateRoot
    {
        public string Name { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public Guid ArtistId { get; set; }
        //[ForeignKey("ArtistId")]
        public Artist Artist { get; set; }
        public Guid? CreatedBy { get; set; }

        //public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        public bool? Deleted { get; set; }
    }
}
