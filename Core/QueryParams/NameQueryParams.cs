using Core.BaseEntities;
using Core.DTOs;
using Core.Entities;
using Core.Enums;

namespace Core.QueryParams;

public class NameQueryParams : PaginationQueryParams
{
    public StatusEnum Status { get; set; }
    public List<GenderEnum>? Genders { get; set; }
    public List<OriginEnum>? Origins { get; set; }
    public string? SearchWord { get; set; }
    public string Ordering { get; set; } = "";
}
