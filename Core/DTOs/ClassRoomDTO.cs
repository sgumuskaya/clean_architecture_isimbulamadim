using Core.BaseEntities;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class ClassRoomDTO : ObjectConverter<ClassRoomDTO, ClassRoom>
    {
        public Guid Id { get; set; }
        public string BranchCode { get; set; }
        public string InviteCode { get; set; }
        public int MaxStudentCount { get; set; }
        public bool Deleted { get; set; }
        public string IpAddress { get; set; }
        public override ClassRoomDTO CopyFields(ClassRoom obj)
        {
            Id = obj.Id;
            BranchCode = obj.BranchCode;
            InviteCode = obj.InviteCode;

            MaxStudentCount = obj.MaxStudentCount;
            Deleted = obj.Deleted;
            IpAddress = obj.IpAddress;

            return this;

        }
    }
}
