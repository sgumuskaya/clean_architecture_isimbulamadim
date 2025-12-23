using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class UpdateContactDTO
    {
        public Guid Id { get; set; }
        public ContactStatusEnum ContactStatus { get; set; }
        public StatusEnum Status { get; set; }
        public string EditorNote { get; set; }
    }
}
