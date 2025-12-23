using Core.BaseEntities;
using Core.Entities;
using Core.Enums;

namespace Core.QueryParams;

public class ContactQueryParams : PaginationQueryParams
{
    public ContactStatusEnum? ContactStatus { get; set; }
    public StatusEnum Status { get; set; }
    public ContactTypeEnum? ContactType { get; set; }
}
