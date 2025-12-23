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
    public class GetContactDetailSpec : Specification<Contact>
    {
        public GetContactDetailSpec(Guid id)
        {
            //Query.Include(x => x.Institution);
            Query.Include(x => x.County).ThenInclude(x => x.Translations);
            Query.Where(x => x.Id == id);
        }
    }
}
