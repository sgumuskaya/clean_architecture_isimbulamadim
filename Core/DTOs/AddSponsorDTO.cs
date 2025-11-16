using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddSponsorDTO
    {
        public Guid? SponsorId { get; set; }
        public SponsorTypeEnum SponsorType { get; set; }
        public LanguageEnum LanguageCode { get; set; }

        public string SponsorName { get; set; }
        public string SponsorShortDesc { get; set; }
        public string SponsorDesc { get; set; }
        public string Logo { get; set; }
        public Guid CountyId { get; set; }
    }
}
