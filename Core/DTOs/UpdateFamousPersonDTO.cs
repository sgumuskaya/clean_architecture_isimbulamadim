using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class UpdateFamousPersonDTO
    {
        public Guid Id { get; set; }
        public string PersonName { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public Guid NameId { get; set; }
        public StatusEnum Status { get; set; }
    }
}
