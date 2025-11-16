using Core.Authorization;
using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.DTOs;
using Core.Errors;
using Core.QueryParams;
using Core.Responses;
using Core.ServiceInterfaces;
using Core.Specifications;
using Core.Specifications.DSEPSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.SchoolServices;
public class SchoolService : ISchoolService
{
    private readonly IRepository _repository;

    public SchoolService(IRepository repository)
    {
        _repository = repository;
    }
    public async Task<ServiceResponse<PagedResponse<SchoolDTO>>> GetAllSchoolsAsync(SchoolQueryParams queryParams)
    {
        var schools = await _repository.PageAsync(queryParams, new GetSchoolSpec(queryParams));
        return ServiceResponse<PagedResponse<SchoolDTO>>.ForSuccess(SchoolDTO.FromObject(schools));
    }
    public async Task<ServiceResponse<SchoolDTO>> GetByIdAsync(Guid id, UserClaims? user = null)
    {
        var school = await _repository.GetByIdAsync(new GetSchoolWithClassRoomsSpec(id));
        if (school == null)
        {
            return ServiceResponse<SchoolDTO>.FromError(new ErrorMessage(System.Net.HttpStatusCode.NotFound,
                $"School with ID {id} does not exist!"));
        }

        var schoolDTO = SchoolDTO.FromObject(school);
        

        return ServiceResponse<SchoolDTO>.ForSuccess(schoolDTO);
    }
    public async Task<ServiceResponse<PagedResponse<ClassRoomDTO>>> GetAllClassRoomsAsync(ClassRoomQueryParams queryParams)
    {
        var ClassRooms = await _repository.PageAsync(queryParams, new GetClassRoomSpec(queryParams));
        return ServiceResponse<PagedResponse<ClassRoomDTO>>.ForSuccess(ClassRoomDTO.FromObject(ClassRooms));
    }
}