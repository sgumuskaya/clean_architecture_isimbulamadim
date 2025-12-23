using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class UpdatePostHitsDTO
    {
        public Guid Id { get; set; }
        public string Url { get; set; }
        public string PostType { get; set; }
        public int UniqueHit { get; set; }
        public int ViewHit { get; set; }
    }
}
