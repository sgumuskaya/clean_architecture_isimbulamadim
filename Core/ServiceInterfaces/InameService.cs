using Core.Authorization;
using Core.BaseEntities;
using Core.DTOs;
using Core.Enums;
using Core.QueryParams;
using Core.Responses;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ServiceInterfaces;
public interface INameService
{
    Task<ServiceResponse<PagedResponse<NameDTO>>> GetAllAsync(NameQueryParams queryParams);
    //Task<ServiceResponse<PostDTO>> GetDetailAsync(Guid? id, string url, string postType, LanguageEnum? language, UserClaims? user = null);
    Task<ServiceResponse> UpdateViewCounts(UpdateNameViewCountsDTO input);
    Task<ServiceResponse> AddName(AddNameDTO input, UserClaims userInput);
    Task<ServiceResponse<NameDetailDTO>> GetDetailAsync(Guid? id, string url, UserClaims? user = null);
    Task<ServiceResponse<NameDTO>> UpdateName(UpdateNameDTO input, UserClaims userInput);
    Task<ServiceResponse> AddFamousPerson(AddFamousPersonDTO input, UserClaims userInput);
    Task<ServiceResponse> UpdateFamousPerson(UpdateFamousPersonDTO input, UserClaims userInput);
    Task<ServiceResponse<PagedResponse<FamousPersonDTO>>> GetFamousPersonsAsync(FamousPersonQueryParams queryParams);
    Task<ServiceResponse<FamousPersonDTO>> GetFamousPersonDetailAsync(Guid id, UserClaims? user = null);
}
