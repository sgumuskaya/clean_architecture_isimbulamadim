using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class InsertBookPageTemplateDTO
    {
        public Guid BookId { get; set; }
        public int PageNumber { get; set; }
        public string TextContentPosition { get; set; }
        public string Image { get; set; }
        public StatusEnum Status { get; set; }
    }
}
