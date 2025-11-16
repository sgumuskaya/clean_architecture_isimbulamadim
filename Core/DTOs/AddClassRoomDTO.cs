using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddClassRoomDTO
    {
        public string BranchCode { get; set; }
        public Guid SchoolId { get; set; }
        public Guid TeacherUserId { get; set; }
        //public string InviteCode { get; set; }
        public int MaxStudentCount { get; set; }
        public string IpAddress { get; set; }
    }
}
