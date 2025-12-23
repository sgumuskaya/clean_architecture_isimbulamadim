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

public interface IUserService
{
    Task<ServiceResponse<PagedResponse<UserDTO>>> GetAllUsers(UserQueryParams queryParams);
    Task<ServiceResponse<UserDTO>> GetByIdAsync(Guid id, UserClaims? user = null);
    Task<ServiceResponse<UserDTO>> GetUserByEmailVerifyCodeAsync(string EmailVerifyCode, UserClaims? user = null);
    Task<ServiceResponse<UserDTO>> GetMyUserDetailAsync(Core.Entities.User user);
    Task<ServiceResponse<UserDTO>> UpdateUserDetail(UpdateUserDTO input, UserClaims? user = null);
    Task<ServiceResponse> SendEmailVerifyCode(string emailVerifyCodeInput, UserClaims? user = null);
    Task<ServiceResponse> VerifyEmailVerifyCode(string emailVerifyCodeInput, UserClaims? user = null);
    Task<ServiceResponse> SendForgotPasswordEmailLink(string emailVerifyCodeInput,string email, UserClaims? user = null);
    Task<ServiceResponse<UserDTO>> GetUserByForgotPasswordEmailVerifyCodeAsync(string EmailVerifyCode, UserClaims? user = null);
    Task<ServiceResponse> ChangePasswordByForgotPasswordLink(ChangePasswordByForgotPasswordDTO input, UserClaims? user = null);
}

