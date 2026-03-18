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
    public class Poll : BaseEntity, IAggregateRoot
    {
        public string QuestionTitle { get; set; }
        public string QuestionContent { get; set; }
        public int TotalVoteCount { get; set; }
        public Guid? UserId { get; set; }
        public User? User { get; set; }
        public ICollection<PollOption> PollOptions { get; set; }
        public StatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
