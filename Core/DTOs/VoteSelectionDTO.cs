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
    public class VoteSelectionDTO : ObjectConverter<VoteSelectionDTO, VoteSelection>
    {
        public Guid Id { get; set; }
        public Guid VoteId { get; set; }
        public Guid PollOptionId { get; set; }

        
        public Guid? UserId { get; set; }
        public UserDTO? User { get; set; }
        public StatusEnum Status { get; set; }
        public override VoteSelectionDTO CopyFields(VoteSelection obj)
        {
            Id = obj.Id;
            VoteId = obj.VoteId;
            PollOptionId = obj.PollOptionId;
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
