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
public interface IPostService
{
    Task<ServiceResponse<PagedResponse<PostDTO>>> GetAllAsync(PostQueryParams queryParams);
    Task<ServiceResponse<PostDTO>> GetDetailAsync(Guid? id, string url, string postType, LanguageEnum? language, UserClaims? user = null);
    Task<ServiceResponse> UpdateHits(UpdatePostHitsDTO input);
    Task<ServiceResponse> AddPost(AddPostDTO input, UserClaims userInput);
    Task<ServiceResponse> UpdatePost(UpdatePostDTO input, UserClaims userInput);
}
