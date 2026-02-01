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
    public class BookDetailDTO : ObjectConverter<BookDetailDTO, Book>
    {
        public Guid Id { get; set; }
        public List<BookPage> Pages { get; set; }
        public List<Asset> Assets { get; set; } 
        public string BookTitle { get; set; }
        public string BookDesc { get; set; }
        public string Guid { get; set; }
        public bool Deleted { get; set; }
        public string IpAddress { get; set; }
        public BookTypeEnum BookType { get; set; }
        public string AuthorName { get; set; }

        public string BookTitlePosition { get; set; }
        public string AuthorNamePosition { get; set; }
        public StatusEnum Status { get; set; }
        public DateTime CreatedAt {  get; set; }
        public DateTime UpdatedAt { get; set; }
        public override BookDetailDTO CopyFields(Book obj)
        {
            Id = obj.Id;
            Pages = obj.Pages;
            BookTitle = obj.BookTitle;
            BookDesc = obj.BookDesc;
            Guid = obj.Guid;
            BookType = obj.BookType;
            AuthorName = obj.AuthorName;
            BookTitlePosition = obj.BookTitlePosition;
            AuthorNamePosition = obj.AuthorNamePosition;
            Status = obj.Status;
            Pages=obj.Pages;
            Assets = obj.Assets;
            CreatedAt= obj.CreatedAt;
            UpdatedAt = obj.UpdatedAt;
            return this;
        }
    }
}
