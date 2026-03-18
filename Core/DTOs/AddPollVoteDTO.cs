using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddPollVoteDTO
    {
        public Guid PollId { get; set; }
        public string Comment { get; set; }
        public ICollection<Guid> Selections { get; set; } = new List<Guid>();
        public StatusEnum Status { get; set; }
        public string IpAddress { get; set; }

    }
}
