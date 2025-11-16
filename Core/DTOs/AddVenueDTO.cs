using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddVenueDTO
    {
        public Guid? VenueId { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public string VenueName { get; set; }
        public string VenueShortDesc { get; set; }
        public string VenueDesc { get; set; }
        public string Lat { get; set; }
        public string Long { get; set; }
        public string MapUrl { get; set; }
        public Guid CountyId { get; set; }
    }
}
