using Core.BaseEntities;
using Core.BaseInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class NameComment : BaseEntity, IAggregateRoot
    {
        public Guid NameId { get; set; }
        public Name Name { get; set; }
        public Guid UserId { get; set; }
        public string VisitorName { get; set; }
        public string VisitorEmail { get; set; }
        public string CommentText { get; set; }
        public string IpAddress { get; set; }
        public StatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }

    }
}
