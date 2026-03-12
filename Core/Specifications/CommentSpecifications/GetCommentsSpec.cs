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
    public class GetCommentsSpec : Specification<Comment>
    {
        List<KeyValuePair<int, int>> AgeRanges { get; set; }
        public GetCommentsSpec(CommentQueryParams queryParams)
        {
            Query.Include(x => x.Name);
            if (queryParams.Status == StatusEnum.WaitingApproval)
            {
                Query.Where(x => queryParams.Status == null || (x.Status == StatusEnum.WaitingApproval));
            }
            else
            {
                Query.Where(x => queryParams.Status == null || (x.Status == StatusEnum.Active || x.Status == StatusEnum.WaitingApproval || x.Status == StatusEnum.Draft));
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
                x.AuthorName.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
                ||
                x.AuthorEmail.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
                ||
                x.CommentTitle.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
                ||
                x.Content.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
                ||
                x.Name.NameTitle.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
                ||
                x.Name.NameDesc.ToLower()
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
