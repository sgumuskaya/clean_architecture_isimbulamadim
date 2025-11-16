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
    public class School : BaseEntity, IAggregateRoot
    {
        public List<ClassRoom> ClassRooms { get; set; }
        public string SchoolName {  get; set; }
        public SchoolTypeEnum SchoolType {  get; set; }
        public string Logo { get; set; }
        public int MaxStudentCount {  get; set; }
        public Guid? SchoolPrincipalId {  get; set; }
        public Guid CountyId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool Deleted { get; set; }
        public string IpAddress {  get; set; }
    }
}
