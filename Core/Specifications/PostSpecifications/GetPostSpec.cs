using Ardalis.Specification;
using Core.Entities;
using Core.QueryParams;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Core.Specifications.DSEPSpecifications
{
    public class GetPostSpec : Specification<Post>
    {
        List<KeyValuePair<int, int>> AgeRanges { get; set; }
        public GetPostSpec(PostQueryParams queryParams)
        {

          
            Query.Include(x => x.Translations);
            if (queryParams.Status == StatusEnum.WaitingApproval)
            {
                Query.Where(x => queryParams.Status == null || (x.Status == StatusEnum.WaitingApproval));
            }
            else
            {
                Query.Where(x => queryParams.Status == null || (x.Status == StatusEnum.Active || x.Status == StatusEnum.WaitingApproval));
            }

            Query.Where(x => queryParams.Type == null || x.PostType == queryParams.Type);
            Query.Where(x => queryParams.SearchWord == null ||
            queryParams.SearchWord == "" ||
            x.Translations[0].PostTitle.Contains(queryParams.SearchWord) ||
            x.Translations[0].PostContent.Contains(queryParams.SearchWord)
            || x.Translations[0].PostTitle.ToLower().Contains(queryParams.SearchWord.ToLower())
            || x.Translations[0].PostContent.ToLower().Contains(queryParams.SearchWord.ToLower())
            );

           
            switch (queryParams.Ordering)
            {
                case "date_desc":
                    {
                        Query.OrderByDescending(x => x.CreatedAt);
                        break;
                    }
                case "date_acs":
                    {
                        Query.OrderBy(x => x.CreatedAt);
                        break;
                    }
              
                default:
                    {
                        Query.OrderByDescending(x => x.CreatedAt);
                        break;
                    }
            }

        }
    }
}
