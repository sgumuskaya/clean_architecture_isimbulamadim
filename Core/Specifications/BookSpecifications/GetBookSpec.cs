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
    public class GetBookSpec : Specification<Book>
    {
        public GetBookSpec(BookQueryParams queryParams)
        {
            //Query.Include(x => x.User);
            Query.Where(x => x.BookType == queryParams.BookType);
            Query.OrderByDescending(e => e.CreatedAt);
        }
    }
}
