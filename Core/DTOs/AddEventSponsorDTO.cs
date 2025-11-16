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
    public class AddEventSponsorDTO
    {
        public Guid EventId { get; set; }
        public Guid SponsorId { get; set; }
        public EventSponsorshipTypeEnum EventSponsorshipType { get; set; }
    }
}
