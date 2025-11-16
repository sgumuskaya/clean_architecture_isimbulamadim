using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class PostTranslation : BaseEntity, IAggregateRoot
    {
        public LanguageEnum LanguageCode { get; set; }
        public string PostTitle { get; set; }
        public string PostSummary { get; set; }
        public string PostContent { get; set; }
        public string Url { get; set; }
        public int Ordering {  get; set; }
        public Guid PostId { get; set; }
        [ForeignKey("PostId")]
        public Post Post { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool? Deleted { get; set; }
    }
}
