using Core.BaseEntities;
using Core.DTOs;
using Core.Entities;
using Core.Enums;

namespace Core.QueryParams;

public class FamousPersonQueryParams : PaginationQueryParams
{
    public StatusEnum Status { get; set; }
    public Guid? NameId { get; set; }
    public string? SearchWord { get; set; }
    public string Ordering { get; set; } = "";
}
