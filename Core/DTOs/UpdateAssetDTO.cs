using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class UpdateAssetDTO
    {
        public Guid? Id { get; set; }
        public string AssetTitle { get; set; }
        //public Guid BookId { get; set; }
        public string AssetGuid { get; set; }
        //public Guid CategoryId { get; set; }
        public int Ordering { get; set; }
    }
}
