using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class UpdateBookCoverPageTemplateDTO
    {
        public Guid BookId { get; set; }
        public string BookTitlePosition { get; set; }
        public string AuthorNamePosition { get; set; }
        public string Image { get; set; }
        public StatusEnum Status { get; set; }
    }
}
