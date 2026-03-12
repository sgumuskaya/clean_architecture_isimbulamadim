using Ardalis.Specification;
using Core.BaseEntities;
using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class FamousPersonDTO : ObjectConverter<FamousPersonDTO, FamousPerson>
    {
        public Guid Id { get; set; }
        public string PersonName { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public Guid NameId { get; set; }
        public string NameTitle { get; set; }
        public StatusEnum Status { get; set; }
        public override FamousPersonDTO CopyFields(FamousPerson obj)
        {
            Id = obj.Id;
            PersonName = obj.PersonName;
            Description = obj.Description;
            Image = obj.Image;
            NameId = obj.NameId;
            NameTitle = obj.Name.NameTitle;
            Status = obj.Status;
            return this;
        }
    }
}
