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
    public class SponsorTranslation : BaseEntity, IAggregateRoot
    {
        public string SponsorName { get; set; }
        public string SponsorShortDesc { get; set; }
        public string SponsorDesc { get; set; }
        public string Logo { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public Guid SponsorId { get; set; }
        //[ForeignKey("SponsorId")]
        public Sponsor Sponsor { get; set; }
        public Guid? CreatedBy { get; set; }

        //public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        public bool? Deleted { get; set; }
    }
}
