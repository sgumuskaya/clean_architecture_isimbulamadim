using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class UpdateBookDTO
    {
        public Guid Id { get; set; }
        public bool Isfree { get; set; }
        public Guid? ProjectId { get; set; }
        //public BookTypeEnum BookType { get; set; }
        public BookVersionTypeEnum? BookVersionType { get; set; }
        public string AuthorName { get; set; }
        public string BookTitle { get; set; }
        public string BookDesc { get; set; }
        //public string BookTitlePosition { get; set; }
        //public string AuthorNamePosition { get; set; }
        //public string Guid { get; set; }
        public StatusEnum Status { get; set; }
        public string? IpAddress { get; set; }
    }
}
