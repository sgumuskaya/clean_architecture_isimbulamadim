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
    public class CommentDTO : ObjectConverter<CommentDTO, Comment>
    {
        public Guid Id { get; set; }
        public string CommentTitle { get; set; }
        public string Content { get; set; }
        public string AuthorName { get; set; }
        public string AuthorEmail { get; set; }
        public string AuthorPhone { get; set; }
        public Guid NameId { get; set; }
        public string NameTitle { get; set; }
        public Guid? UserId { get; set; }
        public UserDTO? User { get; set; }
        public StatusEnum Status { get; set; }
        public override CommentDTO CopyFields(Comment obj)
        {
            Id = obj.Id;
            CommentTitle = obj.CommentTitle;
            Content = obj.Content;
            AuthorName = obj.AuthorName;
            AuthorEmail = obj.AuthorEmail;
            AuthorPhone = obj.AuthorPhone;
            NameId = obj.NameId;
            NameTitle = obj.Name.NameTitle;
            UserId = obj.UserId;
                if (obj.User != null)
                {
                    User = new UserDTO().CopyFields(obj.User);
            }
            Status = obj.Status;
            return this;
        }
    }
}
