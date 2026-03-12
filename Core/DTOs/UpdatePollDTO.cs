using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class UpdatePollDTO
    {
        public Guid Id { get; set; }
        public string QuestionTitle { get; set; }
        public string QuestionContent { get; set; }
        public List<PollOptionDTO> PollOptions { get; set; }
        public StatusEnum Status { get; set; }
    }
}
