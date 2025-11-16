using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddSchoolDTO
    {
        public string SchoolName { get; set; }
        public SchoolTypeEnum SchoolType { get; set; }
        public string Logo { get; set; }
        public int MaxStudentCount { get; set; }
        public Guid? SchoolPrincipalId { get; set; }
        public Guid CountyId { get; set; }
        public string IpAddress { get; set; }
    }
}
