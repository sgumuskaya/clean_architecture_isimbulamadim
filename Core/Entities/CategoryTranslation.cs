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
    public class CategoryTranslation : BaseEntity, IAggregateRoot
    {
        public string CategoryName { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public Guid CategoryId { get; set; }
        //[ForeignKey("CategoryId")]
        public Category Category { get; set; }

        public Guid? CreatedBy { get; set; }

        //public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        public bool? Deleted { get; set; }
    }
}
