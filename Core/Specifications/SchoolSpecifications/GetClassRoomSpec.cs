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
    public class GetClassRoomSpec : Specification<ClassRoom>
    {
        public GetClassRoomSpec(ClassRoomQueryParams queryParams)
        {
            if(queryParams.SchoolId!=null)
                Query.Where(x => x.SchoolId == queryParams.SchoolId);
        }
    }
}
