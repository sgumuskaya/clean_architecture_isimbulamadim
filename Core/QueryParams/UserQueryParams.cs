using Core.BaseEntities;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.QueryParams
{
    public class UserQueryParams : PaginationQueryParams
    {
        public StatusEnum? Status { get; set; }
        public string? SearchWord { get; set; }
        public string Ordering { get; set; } = "";
    }
}
