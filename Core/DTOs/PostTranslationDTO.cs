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
    public class PostTranslationDTO : ObjectConverter<PostTranslationDTO, PostTranslation>
    {
        public Guid Id { get; set; }
        public Guid PostId { get; set; }
        public string PostTitle { get; set; }
        public string PostSummary { get; set; }
        public string PostContent { get; set; }
        public string Url { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public int Ordering { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool? Deleted {  get; set; }
      
        public override PostTranslationDTO CopyFields(PostTranslation obj)
        {
            Id = obj.Id;
            PostId = obj.PostId;
            PostTitle = obj.PostTitle;
            PostSummary = obj.PostSummary;
            PostContent = obj.PostContent;
            Url = obj.Url;
            Ordering = obj.Ordering;
            
            CreatedAt = obj.CreatedAt;
            UpdatedAt = obj.UpdatedAt;
         
            LanguageCode = obj.LanguageCode;
            Deleted=obj.Deleted;
            return this;
        }
    }
}
