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
    public class PostDTO : ObjectConverter<PostDTO, Post>
    {
        public Guid Id { get; set; }
        public PostTypeEnum PostType { get; set; }
        public string PostTitle { get; set; }
        public string PostSummary { get; set; }
        public string PostContent { get; set; }
        public string Url { get; set; }
        public string Image { get; set; }
        public LanguageEnum LanguageCode { get; set; }
       
        public int Ordering { get; set; }
        //public List<PostTranslation> Translations { get; set; }
      
        public StatusEnum Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int uniqueHit { get; set; }
        public int viewHit { get; set; }
        public List<PostDTO> SimilarPosts { get; set; }
        public Guid TranslationId { get; set; }
        public List<PostTranslationDTO> Translations { get; set; }
        public override PostDTO CopyFields(Post obj)
        {
            Id = obj.Id;
            PostTitle = obj.Translations?.FirstOrDefault().PostTitle;
            PostSummary = obj.Translations?.FirstOrDefault().PostSummary;
            PostContent = obj.Translations?.FirstOrDefault().PostContent;
            Url = obj.Translations?.FirstOrDefault().Url;
            Ordering = obj.Translations.FirstOrDefault().Ordering;
            TranslationId = obj.Translations.FirstOrDefault().Id;
            PostType = obj.PostType;
            Image = obj.Image;
            Status = obj.Status;
            CreatedAt = obj.CreatedAt;
            UpdatedAt = obj.UpdatedAt;
            viewHit = obj.viewHit;
            uniqueHit = obj.viewHit;
            LanguageCode = obj.Translations.FirstOrDefault().LanguageCode;
            Translations = PostTranslationDTO.FromObject(obj.Translations)?.ToList();
            return this;
        }
    }
}
