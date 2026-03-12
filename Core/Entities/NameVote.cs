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
    public class NameVote : BaseEntity, IAggregateRoot
    {
        public Guid NameId { get; set; }
        public Name Name { get; set; }
        public VoteTypeEnum VoteType { get; set; }
        public string IpAddress { get; set; }
        public Guid? UserId { get; set; }   
        public string VisitorKey { get; set; } 

        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
