using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class UpdateAssetsContainerDTO
    {
        public Guid BookId { get; set; }
        public List<UpdateAssetsDTO> CategoryAssets { get; set; }
    }
}
