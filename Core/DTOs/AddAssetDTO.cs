using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddAssetDTO
    {
        public string AssetTitle { get; set; }
        public Guid BookId { get; set; }
        public string AssetGuid { get; set; }
        public Guid CategoryId { get; set; }
        public Guid? ClassRoomId { get; set; }
        public bool Deleted { get; set; }
        public string IpAddress { get; set; }
    }
}
