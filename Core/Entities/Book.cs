using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Book : BaseEntity, IAggregateRoot
    {
        public bool IsFree {  get; set; }
        public BookTypeEnum BookType { get; set; }
        public BookVersionTypeEnum? BookVersionType { get; set; }
        public List<BookPage> Pages { get; set; }
        public List<Asset> Assets { get; set; }
        public Guid? BookTemplateId { get; set; }
        public Guid? ProjectId { get; set; }
        public string BookTitle { get; set; }
        public string BookDesc { get; set; }
        public string AuthorName {  get; set; }
        public string? BookTitlePosition {  get; set; }
        public string? AuthorNamePosition {  get; set; }
        public string? Guid {  get; set; }
        public string? IpAddress { get; set; }
        public Guid? ClassRoomId { get; set; }
        public StatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool Deleted { get; set; }
    }
}
