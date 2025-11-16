using Core.BaseEntities;
using Core.BaseInterfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Event:BaseEntity, IAggregateRoot
    {
        //public string EventName { get; set; }
        //public string EventShortDesc {  get; set; }
        //public string EventDesc { get; set; }
        //public string EventPolicies {  get; set; }
        //public string HowToGetThere {  get; set; }
        public List<EventTranslation> Translations { get; set; }
        [ForeignKey("VenueId")]
        public Venue? Venue { get; set; }
        public Guid VenueId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; } 
        public Guid CategoryId { get; set; }


        [ForeignKey("ArtistId")]
        public Artist? Artist { get; set; }
        public Guid ArtistId { get; set; }

        public Guid? CreatedBy { get; set; }

        //public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        public bool? Deleted { get; set; }
    }
    
}
