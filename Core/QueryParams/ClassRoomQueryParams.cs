using Core.BaseEntities;
using Core.Enums;

namespace Core.QueryParams;

public class ClassRoomQueryParams : PaginationQueryParams
{
    public Guid? SchoolId { get; set; }
}
