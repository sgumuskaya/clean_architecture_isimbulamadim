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
    public class EventSponsor : BaseEntity, IAggregateRoot
    {
        public Guid EventId { get; set; }
        [ForeignKey("EventId")]
        public Event Event { get; set; }
        [ForeignKey("SponsorId")]
        public Sponsor Sponsor { get; set; }
        public Guid SponsorId { get; set; }
        public EventSponsorshipTypeEnum EventSponsorshipType { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }

        public bool? Deleted { get; set; }
    }
}
