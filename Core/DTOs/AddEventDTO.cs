using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddEventDTO
    {
        public Guid? EventId { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public string EventName { get; set; }
        public string EventShortDesc { get; set; }
        public string EventDesc { get; set; }
        public string EventPolicies { get; set; }
        public string HowToGetThere { get; set; }
        public Guid VenueId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid ArtistId { get; set; }
    }
}
