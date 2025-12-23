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
    public class GetContactSpec : Specification<Contact>
    {
        public GetContactSpec(ContactQueryParams queryParams)
        {
            //Query.Include(x => x.User);
            //Query.Where(x => x.ContactType == queryParams.ContactType);
            //Query.Include(x => x.Institution);
            Query.Include(x => x.County).ThenInclude(x => x.Translations);
            Query.Where(x => x.Status == queryParams.Status);
            Query.Where(x => queryParams.ContactStatus == null || x.ContactStatus == queryParams.ContactStatus);
            Query.Where(x => queryParams.ContactType == null || x.ContactType == queryParams.ContactType);
            Query.OrderByDescending(e => e.CreatedAt);
        }
    }
}
