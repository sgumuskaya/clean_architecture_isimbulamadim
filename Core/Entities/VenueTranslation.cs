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
    public class VenueTranslation : BaseEntity, IAggregateRoot
    {
        public string VenueName { get; set; }
        public string VenueShortDesc { get; set; }
        public string VenueDesc { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public Guid VenueId { get; set; }
        [ForeignKey("VenueId")]
        public Venue Venue { get; set; }
        public Guid? CreatedBy { get; set; }

        //public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        public bool? Deleted { get; set; }
    }
}
