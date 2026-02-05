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
    public class GetAssetSpec : Specification<Asset>
    {
        public GetAssetSpec(AssetQueryParams queryParams)
        {
            //Query.Include(x => x.User);
            Query.Where(x => queryParams.BookId==null || x.BookId==queryParams.BookId);
            Query.Where(x => !x.Deleted);
            Query.OrderBy(e => e.CreatedAt);
        }
    }
}
