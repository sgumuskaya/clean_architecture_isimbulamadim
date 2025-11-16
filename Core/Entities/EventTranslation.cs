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
    public class EventTranslation : BaseEntity, IAggregateRoot
    {
        
        
        public string EventName { get; set; }
        public string EventShortDesc { get; set; }
        public string EventDesc { get; set; }
        public string EventPolicies { get; set; }
        public string HowToGetThere { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public Guid EventId { get; set; }
        [ForeignKey("EventId")]
        public Event Event { get; set; }
    }
}
