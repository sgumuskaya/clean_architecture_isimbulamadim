using Ardalis.Specification;
using Core.Entities;
using Core.QueryParams;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace Core.Specifications.DSEPSpecifications
{
    public class GetNamesSpec : Specification<Name>
    {
        List<KeyValuePair<int, int>> AgeRanges { get; set; }
        public GetNamesSpec(NameQueryParams queryParams)
        {

            if (queryParams.Status == StatusEnum.WaitingApproval)
            {
                Query.Where(x => queryParams.Status == null || (x.Status == StatusEnum.WaitingApproval));
            }
            else
            {
                Query.Where(x => queryParams.Status == null || (x.Status == StatusEnum.Active || x.Status == StatusEnum.WaitingApproval));
            }

            if (queryParams.Genders != null && queryParams.Genders.Any())
            {
                Query.Where(x => x.Genders.Any(g => queryParams.Genders.Contains(g)));
            }
            if (queryParams.Origins != null && queryParams.Origins.Any())
            {
                Query.Where(x => x.Origins.Any(o => queryParams.Origins.Contains(o)));
            }

            if (!string.IsNullOrWhiteSpace(queryParams.SearchWord))
            {
                var keyword = queryParams.SearchWord.Trim();

                // Contains yerine ILike kullandığımız için % işaretlerini manuel ekliyoruz
                var searchPattern = keyword.ToLower()
            .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
            .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
            .Trim();

                Query.Where(x =>
                x.NameTitle.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
                ||
                x.NameDesc.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
                ||
                x.ShortDesc.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
            );
            }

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
                case "name_desc":
                    {
                        Query.OrderByDescending(x => x.NameTitle);
                        break;
                    }
                case "name_acs":
                    {
                        Query.OrderBy(x => x.NameTitle);
                        break;
                    }
                default:
                    {
                        Query.OrderByDescending(x => x.CreatedAt);
                        break;
                    }
            }

        }
        [DbFunction("unaccent", "public")]
        public static string Unaccent(string text)
        {
            // Bu metodun içi boş kalır, çünkü sadece LINQ tarafından SQL'e çevrilmek için var.
            throw new NotSupportedException("Bu metot sadece LINQ sorgularında kullanılabilir.");
        }
    }
}
