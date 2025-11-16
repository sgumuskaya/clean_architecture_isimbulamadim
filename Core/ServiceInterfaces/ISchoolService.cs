using Core.Authorization;
using Core.BaseEntities;
using Core.DTOs;
using Core.QueryParams;
using Core.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ServiceInterfaces;
public interface ISchoolService { 
    Task<ServiceResponse<PagedResponse<SchoolDTO>>> GetAllSchoolsAsync(SchoolQueryParams queryParams);
    Task<ServiceResponse<SchoolDTO>> GetByIdAsync(Guid id, UserClaims? user = null);
    Task<ServiceResponse<PagedResponse<ClassRoomDTO>>> GetAllClassRoomsAsync(ClassRoomQueryParams queryParams);
}