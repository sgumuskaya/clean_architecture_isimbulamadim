using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddPostDTO
    {
        public Guid? PostId { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public PostTypeEnum PostType { get; set; }
        public string PostTitle { get; set; }
        public string PostSummary { get; set; }
        public string PostContent { get; set; }
        public string Url { get; set; }
        public int Ordering { get; set; }
        public string Image {  get; set; }
    }
}
