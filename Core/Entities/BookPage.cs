using Core.BaseEntities;
using Core.BaseInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class BookPage : BaseEntity, IAggregateRoot
    {
        public Book Book { get; set; }
        public Guid BookId { get; set; }
        public Guid? PageParentId { get; set; }
        
        public int PageNumber {  get; set; }
        public string TextContentPosition {  get; set; }
        public string TextContent {  get; set; }
        public string Image {  get; set; }
        public Guid UserId { get; set; }
        public string IpAddress {  get; set; }
        public StatusEnum Status { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? CreatedBy { get; set; }
        public bool? Deleted { get; set; }
    }
}
