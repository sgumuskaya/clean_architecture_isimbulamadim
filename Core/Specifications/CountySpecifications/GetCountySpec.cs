using Ardalis.Specification;
using Core.DTOs;
using Core.Entities;
using Core.QueryParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Core.Specifications.DSEPSpecifications
{
    public class GetCountySpec : Specification<County>
    {
        public GetCountySpec(CountyQueryParams queryParams)
        {
            //Query.Include(x => x.User);
            //Query.Where(x => x.CountyType == queryParams.CountyType);
            Query.Include(x => x.Translations);
            Query.Include(x => x.Translations.Where(x => x.LanguageCode == queryParams.Language));   
            Query.OrderBy(e => e.Translations[0].CountyName);
        }
    }
}
