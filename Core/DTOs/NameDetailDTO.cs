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
    public class NameDetailDTO : ObjectConverter<NameDetailDTO, Name>
    {
        public Guid Id { get; set; }
        public string NameTitle { get; set; }
        public string NameDesc { get; set; }
        public string ShortDesc { get; set; }
        public int LikeCount { get; set; }
        public int DislikeCount { get; set; }
        public int CommentCount { get; set; }
        public int FavoriteCount { get; set; }
        public List<GenderEnum> Genders { get; set; }
        public List<OriginEnum> Origins { get; set; }
        public List<string> Keywords { get; set; }
        public ICollection<CommentDTO> Comments { get; set; }
        public ICollection<FamousPersonDTO> FamousPersons { get; set; }
        //public ICollection<NameVote> Votes { get; set; }
        public StatusEnum Status { get; set; }
        public int ViewCount { get; set; }
        public int UniqueViewCount { get; set; }
        public string Url { get; set; } 
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public override NameDetailDTO CopyFields(Name obj)
        {
            Id = obj.Id;
            NameTitle = obj.NameTitle;
            NameDesc = obj.NameDesc;
            ShortDesc = obj.ShortDesc;
            LikeCount = obj.LikeCount;
            DislikeCount = obj.DislikeCount;
            CommentCount = obj.CommentCount;
            FavoriteCount = obj.FavoriteCount;
            Genders = obj.Genders;
            Origins = obj.Origins;
            Keywords = obj.Keywords;
            Status = obj.Status;
            Comments = CommentDTO.FromObject(obj.Comments)?.ToList();
            FamousPersons = FamousPersonDTO.FromObject(obj.FamousPersons)?.ToList();
            //Votes = obj.Votes;
            Status = obj.Status;
            Url = obj.Url;
            ViewCount = obj.ViewCount;
            UniqueViewCount = obj.UniqueViewCount;
            CreatedAt = obj.CreatedAt;
            UpdatedAt = obj.UpdatedAt;
            return this;
        }
    }
}
