using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddCountyDTO
    {
        public Guid? CountyId { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public string CountyName { get; set; }
        public CountyTypeEnum CountyType { get; set; }
        public Guid? CountyParentId { get; set; }
    }
}
