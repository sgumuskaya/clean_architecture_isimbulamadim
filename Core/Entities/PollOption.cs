using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class PollOption : BaseEntity, IAggregateRoot
    {
        public Guid PollId { get; set; }
        public Poll Poll { get; set; }
        public string Text { get; set; }
        public ICollection<Vote> Votes { get; set; }
        public int VoteCount { get; set; }
        public Guid? UserId { get; set; }
        public User? User { get; set; }
        public Guid? NameId { get; set; }
        public Name? Name { get; set; }
        public StatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
