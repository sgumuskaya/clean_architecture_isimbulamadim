using Core.BaseEntities;
using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class ContactDTO : ObjectConverter<ContactDTO, Contact>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public Guid? CountyId { get; set; }
        public Guid? InstitutionId { get; set; }

        public ContactTypeEnum ContactType { get; set; }
        public string AgeRange { get; set; }
        public StatusEnum Status { get; set; }
        public ContactStatusEnum ContactStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public string EditorNote { get; set; }
        public County County { get; set; }
        public override ContactDTO CopyFields(Contact obj)
        {
            Id = obj.Id;
            Name = obj.Name;
            Email = obj.Email;
            Subject = obj.Subject;
            Message = obj.Message;
            CountyId = obj.CountyId;
            ContactType = obj.ContactType;
            AgeRange = obj.AgeRange;
            Status = obj.Status;
            ContactStatus = obj.ContactStatus;
            CreatedAt = obj.CreatedAt;
            EditorNote = obj.EditorNote;
            County = obj.County;

            return this;
        }
    }
}
