using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddCategoryDTO
    {
        public Guid? CategoryId { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public string CategoryName { get; set; }
        public CategoryTypeEnum CategoryType { get; set; }
        public Guid? CategoryParentId { get; set; }
    }
}
