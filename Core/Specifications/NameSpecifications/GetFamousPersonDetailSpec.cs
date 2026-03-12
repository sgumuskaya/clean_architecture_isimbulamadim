using Ardalis.Specification;
using Core.Entities;
using Core.Enums;
using Core.QueryParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Core.Specifications.DSEPSpecifications
{
    public class GetFamousPersonDetailSpec : Specification<FamousPerson>
    {
        public GetFamousPersonDetailSpec(Guid id)
        {
            Query.Include(x => x.Name);
            Query.Where(x => x.Id == id);
        }
    }
}
