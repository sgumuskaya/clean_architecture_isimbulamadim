using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Comment : BaseEntity, IAggregateRoot
    {
        public string CommentTitle { get; set; }
        public string Content { get; set; }
        public string AuthorName { get; set; }
        public string AuthorEmail { get; set; }
        public string AuthorPhone { get; set; }
        public Guid NameId { get; set; }
        public Name Name { get; set; }
        public Guid? UserId { get; set; }
        public User? User { get; set; }
        public StatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
