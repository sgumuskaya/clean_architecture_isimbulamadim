using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddCommentDTO
    {
        public string CommentTitle { get; set; }
        public string Content { get; set; }
        public string AuthorName { get; set; }
        public string AuthorEmail { get; set; }
        public string AuthorPhone { get; set; }
        public Guid NameId { get; set; }
        public Guid? UserId { get; set; }
        public StatusEnum Status { get; set; }
    }
}
