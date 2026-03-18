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
    public class Vote : BaseEntity, IAggregateRoot
    {
        public Guid PollId { get; set; }
        public Poll Poll { get; set; }
        public string Comment {  get; set; }
        public ICollection<VoteSelection> Selections { get; set; } = new List<VoteSelection>();
        public Guid? UserId { get; set; }
        public User? User { get; set; }
        public string IpAddress { get; set; }
        public StatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
