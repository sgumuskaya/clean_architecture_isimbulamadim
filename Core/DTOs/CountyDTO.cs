using Ardalis.Specification;
using Core.BaseEntities;
using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class CountyDTO : ObjectConverter<CountyDTO, County>
    {
        public Guid Id { get; set; }
        public string CountyName {  get; set; }
        public CountyTypeEnum CountyType { get; set; }
        
        public override CountyDTO CopyFields(County obj)
        {
            Id = obj.Id;
            CountyName = obj.Translations?[0].CountyName;
            CountyType = obj.CountyType;
            return this;
        }
    }


}
