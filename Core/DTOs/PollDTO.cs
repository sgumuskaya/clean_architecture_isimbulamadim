using Ardalis.Specification;
using Core.BaseEntities;
using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class PollDTO : ObjectConverter<PollDTO, Poll>
    {
        public Guid Id { get; set; }
        public string QuestionTitle { get; set; }
        public string QuestionContent { get; set; }
        public List<PollOptionDTO> PollOptions { get; set; }
        public Guid? UserId { get; set; }
        public UserDTO? User { get; set; }
        public StatusEnum Status { get; set; }
        public int TotalVoteCount { get; set; }
        public override PollDTO CopyFields(Poll obj)
        {
            Id = obj.Id;
            QuestionTitle = obj.QuestionTitle;
            QuestionContent = obj.QuestionContent;
            PollOptions = PollOptionDTO.FromObject(obj.PollOptions)?.ToList();
            UserId = obj.UserId;
            if (obj.User != null)
            {
                User = new UserDTO().CopyFields(obj.User);
            }
            Status = obj.Status;
            TotalVoteCount = obj.TotalVoteCount;
            return this;
        }
    }
}
