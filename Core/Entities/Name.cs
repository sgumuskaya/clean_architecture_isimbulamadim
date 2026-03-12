using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Name : BaseEntity, IAggregateRoot
    {
        public string NameTitle { get; set; }
        public string NameDesc { get; set; }
        public string ShortDesc { get; set; }
        public int LikeCount { get; set; }
        public int DislikeCount { get; set; }
        public int CommentCount { get; set; }
        public int FavoriteCount { get; set; }  
        public string Url { get; set; } 
        public List<GenderEnum> Genders { get; set; }
        public List<OriginEnum> Origins { get; set; }
        public List<string> Keywords { get; set; }  
        public ICollection<NameComment> Comments { get; set; }
        public ICollection<FamousPerson> FamousPersons { get; set; }
        public ICollection<NameVote> Votes { get; set; }
        public int ViewCount { get; set; }
        public int UniqueViewCount { get; set; }
        public StatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
