using Ardalis.Specification;
using Core.BaseEntities;
using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class SchoolDTO : ObjectConverter<SchoolDTO, School>
    {
        public Guid Id { get; set; }
        public List<ClassRoomDTO> ClassRooms { get; set; }
        public string SchoolName { get; set; }
        public SchoolTypeEnum SchoolType { get; set; }
        public string Logo { get; set; }
        public int MaxStudentCount { get; set; }
        public Guid? SchoolPrincipalId { get; set; }
        public Guid CountyId { get; set; }
        //public Guid CreatedBy { get; set; }
        //public Guid? UpdatedBy { get; set; }
        public bool Deleted { get; set; }
        public string IpAddress { get; set; }
        public override SchoolDTO CopyFields(School obj)
        {
            Id = obj.Id;
            ClassRooms = obj.ClassRooms?.Select(classroom => ClassRoomDTO.FromObject(classroom)).ToList() ?? [];
            SchoolName = obj.SchoolName;
            SchoolType = obj.SchoolType;
            Logo = obj.Logo;
            MaxStudentCount= obj.MaxStudentCount;
            SchoolPrincipalId= obj.SchoolPrincipalId;
            CountyId= obj.CountyId;
            //User = new UserDTO { UserId = obj.Id };
            return this;
        }
    }
}
