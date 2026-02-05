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
    public class Asset : BaseEntity, IAggregateRoot
    {
        public string AssetTitle { get; set; }
        public Guid BookId { get; set; }
        public Book Book { get; set; }
        public string AssetGuid {  get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        public int Ordering { get; set; }   
        public string IpAddress { get; set; }
        public Guid ClassRoomId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool Deleted { get; set; }
    }
}
