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
    public class BookAsset : BaseEntity, IAggregateRoot
    {
        public int BookPageId { get; set; }
        public int AssetId { get; set; }
        public string leftPosition { get; set; }
        public string topPosition { get; set; }
        public double width {  get; set; }
        public double height { get; set; }
        public int rotate {  get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool Deleted { get; set; }
    }
}
