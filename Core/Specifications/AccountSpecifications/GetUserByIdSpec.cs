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
    public class GetUserByIdSpec : Specification<User>
    {
        public GetUserByIdSpec(Guid id)
        {
            //Query.Include(x => x.User);
            //Query.Include(x => x.Institution);
            ////Query.Where(x => x.UserType == queryParams.UserType);
            //Query.Where(x => queryParams.UserId == Guid.Empty || x.Id == queryParams.UserId);
            //Query.Where(x => queryParams.UserId == Guid.Empty || x.UserId == queryParams.UserId);
            //Query.Where(x => queryParams.InstitutionId == Guid.Empty || x.InstitutionId == queryParams.InstitutionId);
            //Query.Where(x => x.Status == queryParams.Status);
            Query.Where(x => x.Id == id);

        }
    }
}
