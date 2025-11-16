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
    public class Category : BaseEntity, IAggregateRoot
    {
        public CategoryTypeEnum CategoryType { get; set; }
        //public Guid? CategoryParentId { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? CategoryParentId { get; set; }
        [ForeignKey("CategoryParentId")]
        public Category CategoryParent { get; set; }
        public List<CategoryTranslation> Translations { get; set; }

        //public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        public bool? Deleted { get; set; }
    }
}
