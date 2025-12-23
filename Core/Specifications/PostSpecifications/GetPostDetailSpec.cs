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
    public class GetGetPostDetailSpec : Specification<Post>
    {
        public GetGetPostDetailSpec(Guid? id, string? url, string? postType, LanguageEnum? language)
        {
            Query.Include(x => x.Translations);
            Query.Where(x => id == null || x.Id == id);
            Query.Where(x => url == null || x.Translations.Any(x=> x.Url==url));
            Query.Where(x => postType == null || x.PostType.ToString() == postType);
            Query.Where(x => language == null || x.Translations.Any(x => x.LanguageCode == language));
        }
    }
}
