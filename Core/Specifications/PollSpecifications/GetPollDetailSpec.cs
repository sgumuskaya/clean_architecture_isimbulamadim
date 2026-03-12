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
    public class GetPollDetailSpec : Specification<Poll>
    {
        public GetPollDetailSpec(Guid id)
        {
            Query.Include(x => x.PollOptions).ThenInclude(y=> y.Name);
            Query.Where(x => x.Id == id);
        }
    }
}
