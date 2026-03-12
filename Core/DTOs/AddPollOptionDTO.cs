using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddPollOptionDTO
    {
        public string Text { get; set; }
        public Guid? NameId { get; set; }
    }
}
