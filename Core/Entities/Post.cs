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
    public class Post : BaseEntity, IAggregateRoot
    {
        public PostTypeEnum PostType { get; set; }
        public List<PostTranslation> Translations { get; set; }
        public string Image { get; set; }
        public int uniqueHit { get; set; }
        public int viewHit { get; set; }
        public Guid? CreatedBy { get; set; }
        //public DateTime? UpdatedAt { get; set; }
        public Guid? UpdatedBy { get; set; }
        public StatusEnum Status { get; set; }

        public bool? Deleted { get; set; }
    }
}
