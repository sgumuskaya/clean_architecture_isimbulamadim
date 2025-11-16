using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class County : BaseEntity, IAggregateRoot
    {
        public CountyTypeEnum CountyType { get; set; }
        [ForeignKey("CountyParentId")]
        public Guid? CountyParentId { get; set; }
        public County? CountyParent { get; set; }
        public Guid? CreatedBy { get; set; }
        public List<CountyTranslation> Translations { get; set; }

        //public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        public bool? Deleted { get; set; }
    }
}
