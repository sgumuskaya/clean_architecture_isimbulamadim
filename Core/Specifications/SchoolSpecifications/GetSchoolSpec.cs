using Ardalis.Specification;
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
    public class GetSchoolSpec : Specification<School>
    {
        public GetSchoolSpec(SchoolQueryParams queryParams)
        {
            //Query.Include(x => x.User);
            Query.Where(x => x.SchoolType == queryParams.SchoolType);
            Query.OrderByDescending(e => e.CreatedAt);
        }
    }
}
