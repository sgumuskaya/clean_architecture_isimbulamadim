using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddContactDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public Guid? CountyId { get; set; }
        //public Guid? InstitutionId { get; set; }
        public string? CountyName { get; set; }
        //public string InstitutionName { get; set; }
        //public string AgeRange { get; set; }
        public ContactTypeEnum ContactType { get; set; }
        public string IpAddress { get; set; }
        public StatusEnum Status { get; set; }
    }
}
