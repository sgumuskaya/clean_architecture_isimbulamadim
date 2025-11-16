using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class GetEventSponsorsDTO
    {
        public Guid? EventId { get; set; }
        public LanguageEnum Language { get; set; }
    }
}
