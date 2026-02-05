using Core.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.QueryParams
{
    public class AssetQueryParams : PaginationQueryParams
    {
        public Guid? BookId { get; set; }
    }
}
