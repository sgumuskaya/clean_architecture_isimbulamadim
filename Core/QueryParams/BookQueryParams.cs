using Core.BaseEntities;
using Core.Enums;

namespace Core.QueryParams;

public class BookQueryParams : PaginationQueryParams
{
    public BookTypeEnum BookType { get; set; }
}
