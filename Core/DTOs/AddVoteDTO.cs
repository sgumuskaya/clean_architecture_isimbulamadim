using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddVoteDTO
    {
        public Guid PollId {  get; set; }
        public List<AddPollOptionDTO> PollOptions { get; set; }
    }
}
