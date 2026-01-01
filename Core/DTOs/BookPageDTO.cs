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
    public class BookPageDTO : ObjectConverter<BookPageDTO, BookPage>
    {
        public Guid Id { get; set; }
        public Book Book { get; set; }
        public int PageNumber { get; set; }
        public string TextContentPosition { get; set; }
        public string TextContent {  get; set; }
        public string Image { get; set; }
        public StatusEnum Status { get; set; }
        public override BookPageDTO CopyFields(BookPage obj)
        {
            Id = obj.Id;
            Book = obj.Book;
            PageNumber = obj.PageNumber;
            TextContentPosition = obj.TextContentPosition;
            TextContent = obj.TextContent;
            Image = obj.Image;
            Status = obj.Status;
            return this;
        }
    }
}
