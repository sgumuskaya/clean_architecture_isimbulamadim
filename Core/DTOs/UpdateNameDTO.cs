using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class UpdateNameDTO
    {
        public Guid Id { get; set; }
        public string NameTitle { get; set; }
        public string NameDesc { get; set; }
        public string ShortDesc { get; set; }
        public List<GenderEnum> Genders { get; set; }
        public List<OriginEnum> Origins { get; set; }
        public List<string> Keywords { get; set; }
        public string Url { get; set; }
        public StatusEnum Status { get; set; }
    }
}
