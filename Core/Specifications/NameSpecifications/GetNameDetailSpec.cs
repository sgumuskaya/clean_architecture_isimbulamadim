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
    public class GetGetNameDetailSpec : Specification<Name>
    {
        public GetGetNameDetailSpec(Guid? id, string? url)
        {
            Query.Include(x => x.FamousPersons);
            Query.Include(x => x.Comments);
            Query.Where(x => id == null || id==Guid.Empty || x.Id == id);
            Query.Where(x => url == null || url == "" || x.Url==url);
          
        }
    }
}
