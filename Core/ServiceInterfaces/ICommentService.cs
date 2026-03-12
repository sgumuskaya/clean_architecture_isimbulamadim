using Core.Authorization;
using Core.BaseEntities;
using Core.DTOs;
using Core.QueryParams;
using Core.Responses;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ServiceInterfaces;

public interface ICommentService
{
    Task<ServiceResponse> AddComment(AddCommentDTO input, UserClaims userInput);
    Task<ServiceResponse> UpdateComment(UpdateCommentDTO input, UserClaims userInput);
    Task<ServiceResponse<PagedResponse<CommentDTO>>> GetCommentsAsync(CommentQueryParams queryParams);
    Task<ServiceResponse<CommentDTO>> GetCommentDetailAsync(Guid id, UserClaims? user = null);
}
