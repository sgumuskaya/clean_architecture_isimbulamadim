using Core.BaseEntities;
using Core.DTOs;
using Core.Entities;
using Core.Enums;

namespace Core.QueryParams;

public class PostQueryParams : PaginationQueryParams
{
    public StatusEnum Status { get; set; }
    public PostTypeEnum? Type { get; set; }
    public string? SearchWord { get; set; }
    public string Ordering { get; set; } = "";
}
