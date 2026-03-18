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
    public class VoteDTO : ObjectConverter<VoteDTO, Vote>
    {
        public Guid Id { get; set; }
        public Guid PollId { get; set; }
        public PollDTO Poll { get; set; }
        public string Comment { get; set; }
        public ICollection<VoteSelectionDTO> Selections { get; set; } = new List<VoteSelectionDTO>();
        public Guid? UserId { get; set; }
        public UserDTO? User { get; set; }
        public StatusEnum Status { get; set; }
        public override VoteDTO CopyFields(Vote obj)
        {
            Id = obj.Id;
            PollId = obj.PollId;
            Comment = obj.Comment;
            Selections = VoteSelectionDTO.FromObject(obj.Selections)?.ToList();
            UserId = obj.UserId;
            if (obj.User != null)
            {
                User = new UserDTO().CopyFields(obj.User);
            }
            Status = obj.Status;
            return this;
        }
    }
}
