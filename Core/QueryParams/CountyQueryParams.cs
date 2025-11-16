using Core.BaseEntities;
using Core.Enums;

namespace Core.QueryParams;

public class CountyQueryParams : PaginationQueryParams
{
    public CountyTypeEnum CountyType { get; set; }
    public LanguageEnum Language { get; set; }
}
