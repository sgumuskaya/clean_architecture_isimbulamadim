using Core.BaseEntities;
using Core.BaseInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class FamousPerson : BaseEntity, IAggregateRoot
    {
        public string PersonName { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public Guid NameId { get; set; }
        public Name Name { get; set; }
        public StatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
