using Core.BaseEntities;
using Core.Enums;

namespace Core.QueryParams;

public class SchoolQueryParams : PaginationQueryParams
{
    public SchoolTypeEnum SchoolType { get; set; }
}
