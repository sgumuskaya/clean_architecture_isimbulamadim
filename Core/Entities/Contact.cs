using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Contact : BaseEntity, IAggregateRoot
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public Guid? CountyId { get; set; }
        public County County { get; set; }
        //public Guid? InstitutionId { get; set; }
        //public Institution Institution { get; set; }
        public ContactTypeEnum ContactType { get; set; }
        public string AgeRange { get; set; }
        public string EditorNote { get; set; }
        public StatusEnum Status { get; set; }
        public ContactStatusEnum ContactStatus { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string IpAddress { get; set; }
    }
}
