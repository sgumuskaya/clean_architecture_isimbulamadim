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
    public class PollOptionDTO : ObjectConverter<PollOptionDTO, PollOption>
    {
        public Guid Id { get; set; }
        public string Text { get; set; }
        public Guid? NameId { get; set; }
        public string NameTitle { get; set; }
        public int VoteCount { get; set; }
        public double VoteAverage { get; set; }
        //public StatusEnum Status { get; set; }
        public override PollOptionDTO CopyFields(PollOption obj)
        {
            Id = obj.Id;
            Text = obj.Text;
            NameId = obj?.NameId;
            NameTitle = obj.Name?.NameTitle;
            VoteCount = obj.VoteCount;
            VoteAverage = Convert.ToDouble(Convert.ToDouble(obj.VoteCount) / Convert.ToDouble(obj.Poll.TotalVoteCount));
            VoteAverage = Math.Round(VoteAverage,2);
            //Status = obj.Status;
            return this;
        }
    }
}
