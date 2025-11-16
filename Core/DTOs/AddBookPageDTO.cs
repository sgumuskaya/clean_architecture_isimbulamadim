using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddBookPageDTO
    {
        public Guid? PageParentId { get; set; }
        public Guid BookId { get; set; }
        public int PageNumber { get; set; }
        public string TextContentPosition { get; set; }
        public string TextContent { get; set; }
        public string Image { get; set; }
        public string IpAddress { get; set; }
        public StatusEnum Status { get; set; }
    }
}
