using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class ClassRoom : BaseEntity, IAggregateRoot
    {
        public School School { get; set; }
        public string BranchCode { get; set; }
        public Guid SchoolId { get; set; }
        public User TeacherUser { get; set; }
        public Guid TeacherUserId { get; set; }
        public string InviteCode {  get; set; }
        public int MaxStudentCount { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool Deleted { get; set; }
        public string IpAddress { get; set; }
    }
}
