using Core.BaseEntities;
using Core.BaseInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class VoteSelection : BaseEntity, IAggregateRoot
    {
        public Guid VoteId { get; set; }
        public Guid PollOptionId {  get; set; }
        public Vote Vote { get; set; }
        public PollOption PollOption { get; set; }
        public Guid? UserId { get; set; }
        public User? User { get; set; }
        public string IpAddress { get; set; }
        public StatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
