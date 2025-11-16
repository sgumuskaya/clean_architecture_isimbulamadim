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
    public class GetSchoolWithClassRoomsSpec : Specification<School>
    {
        public GetSchoolWithClassRoomsSpec(Guid id)
        {
            //Query.Include(x => x.User);
            Query.Where(x => x.Id == id);
            Query.Include(x => x.ClassRooms);
            Query.OrderByDescending(e => e.CreatedAt);
        }
    }
}
