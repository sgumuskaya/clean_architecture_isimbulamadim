using System.Net;
using Azure.Core;
using Backend.Models;
using Core.Authorization;
using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands.AccountCommands;
using Core.Commands.RefreshTokenCommands;
using Core.DTOs;
using Core.Entities;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.QueryParams;
using Core.Responses;
using Core.ServiceInterfaces;
using Irony.Parsing;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;

namespace Backend.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class AccountController : BaseController
{
    private readonly IRepository _repository;
    private readonly IUserService _iUserService;
    private readonly IConfiguration _configuration;
    public AccountController(IMediator mediator, IRepository repository, IUserService iUserService, IConfiguration configuration) : base(mediator)
    {
        _repository = repository;
        _iUserService = iUserService;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<ActionResult<RequestResponse<LoginResponseDTO>>> Login([FromBody] LoginDTO credentials)
    {
        try
        {
            var result = await Mediator.Send(new GetAccountByEmailAndPasswordQuery(
                credentials.Email, PasswordUtils.HashPassword(credentials.Password)
            ));

            var token = await Mediator.Send(new ComputeValidationTokenCommand(result.Email, DateTime.UtcNow, TimeSpan.FromMinutes(30)));
            var refreshToken = await Mediator.Send(new ComputeRefreshTokenCommand(result.Email, DateTime.UtcNow, TimeSpan.FromHours(1)));
            await Mediator.Send(new SaveRefreshTokenCommand(new AddRefreshTokenDTO()
            {
                Email = result.Email,
                Token = refreshToken,
                ExpirationDate = DateTime.UtcNow.Add(TimeSpan.FromHours(1))
            }));

            // TODO: validity: token - 30m, refresh token - 1h

            var response = FromServiceResponse(ServiceResponse<LoginResponseDTO>.ForSuccess(new LoginResponseDTO()
            {
                Token = token,
                RefreshToken = refreshToken,
                RequirePasswordChange = result.RequirePasswordChange,
                User = UserDTO.FromObject(result)
            }));

            //return FromServiceResponse(ServiceResponse<LoginResponseDTO>.ForSuccess(new LoginResponseDTO() { Token = token, RefreshToken = refreshToken, RequirePasswordChange = result.RequirePasswordChange }));
            return response;
        }
        catch (NotFoundException ex)
        {
            return ErrorMessageResult<LoginResponseDTO>(new ErrorMessage(HttpStatusCode.NotFound, "A user with the provided email address was not found!", ErrorCodes.UserNotFound));
        }
        catch (BadRequestException)
        {
            return ErrorMessageResult<LoginResponseDTO>(new ErrorMessage(HttpStatusCode.Forbidden, "The provided credentials are invalid!", ErrorCodes.InvalidCredentials));
        }
    }

    [HttpPost]
    public async Task<ActionResult<RequestResponse<LoginResponseDTO>>> Register([FromBody] RegisterUserDTO user)
    {
        try
        {
            if (user.Name == String.Empty)
            {
                return ErrorMessageResult<LoginResponseDTO>(new ErrorMessage(HttpStatusCode.Conflict, "Please enter your name", ErrorCodes.BadRequest));
            }
            if (user.Surname == String.Empty)
            {
                return ErrorMessageResult<LoginResponseDTO>(new ErrorMessage(HttpStatusCode.Conflict, "Please enter your surname", ErrorCodes.BadRequest));
            }
            if (!EmailValidator.IsValidEmail_RegexSimple(user.Email))
            {
                return ErrorMessageResult<LoginResponseDTO>(new ErrorMessage(HttpStatusCode.Conflict, "Please enter a valid email address.", ErrorCodes.BadRequest));
            }
            var existingUser = await Mediator.Send(new TryGetAccountByEmailQuery(user.Email));

            if (existingUser != null)
            {
                return ErrorMessageResult<LoginResponseDTO>(new ErrorMessage(HttpStatusCode.Conflict, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
            }
            if (!PasswordValidator.Validate(user.Password, out var errors))
            {
                // errors listesini UI'ye gönder veya birleştirip tek satırda göster
                Console.WriteLine(string.Join(" ", errors));
                return ErrorMessageResult<LoginResponseDTO>(new ErrorMessage(HttpStatusCode.Conflict, string.Join(" ", errors), ErrorCodes.BadRequest));
            }
            if (user.Password != user.Password2)
            {
                return ErrorMessageResult<LoginResponseDTO>(new ErrorMessage(HttpStatusCode.Conflict, "'Password' and 'Confirm Password' must be the same.", ErrorCodes.CompanyUserAlreadyExists));

            }



            //if (!user.Roles.Any()
            //    &&user.Roles.Contains(Role.Admin))
            //{
            //    user.Roles.Remove(Role.Admin);
            //}
            if (user.CountyId == Guid.Empty)
            {
                var newUser = new User
                {
                    Name = user.Name,
                    Surname = user.Surname,
                    Email = user.Email,
                    Password = PasswordUtils.HashPassword(user.Password),
                    Roles = new List<Role> { user.Role },
                    Language = user.Language,
                    EmailUpdatePermission = user.EmailUpdatePermission,
                    emailVerifyCode="",
                    forgotPasswordEmailVerifyCode=""
                };

                var userEntity = await _repository.AddAsync(newUser);
            }
            else
            {
                var newUser = new User
                {
                    Name = user.Name,
                    Surname = user.Surname,
                    Email = user.Email,
                    Password = PasswordUtils.HashPassword(user.Password),
                    Roles = new List<Role> { user.Role },
                    CountyId = user.CountyId,
                    Language = user.Language,
                    EmailUpdatePermission = user.EmailUpdatePermission,
                    emailVerifyCode = "",
                    forgotPasswordEmailVerifyCode = ""
                };

                var userEntity = await _repository.AddAsync(newUser);
            }

            //Login
            var credentials = new LoginDTO() { Email = user.Email, Password = user.Password };

            var result = await Mediator.Send(new GetAccountByEmailAndPasswordQuery(
               credentials.Email, PasswordUtils.HashPassword(credentials.Password)
           ));


            var token = await Mediator.Send(new ComputeValidationTokenCommand(result.Email, DateTime.UtcNow, TimeSpan.FromMinutes(30)));
            var refreshToken = await Mediator.Send(new ComputeRefreshTokenCommand(result.Email, DateTime.UtcNow, TimeSpan.FromHours(1)));
            await Mediator.Send(new SaveRefreshTokenCommand(new AddRefreshTokenDTO()
            {
                Email = result.Email,
                Token = refreshToken,
                ExpirationDate = DateTime.UtcNow.Add(TimeSpan.FromHours(1))
            }));

            var response = FromServiceResponse(ServiceResponse<LoginResponseDTO>.ForSuccess(new LoginResponseDTO()
            {
                Token = token,
                RefreshToken = refreshToken,
                RequirePasswordChange = result.RequirePasswordChange,
                User = UserDTO.FromObject(result)
            }));
            //Login

      
            UserClaims userClaims = new UserClaims(user.Email,UserRoles.User, new List<Role> { user.Role });

            var serviceResponse = await _iUserService.SendEmailVerifyCode(null, userClaims);

            return response;
        }
        catch (ForbiddenException)
        {
            return ErrorMessageResult<LoginResponseDTO>(new ErrorMessage(HttpStatusCode.Forbidden, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
        }
    }

    [HttpGet]
    public async Task<ActionResult<RequestResponse<PagedResponse<UserDTO>>>> GetUsers([FromQuery] UserQueryParams queryparams)
    {
        var serviceResponse = await _iUserService.GetAllUsers(queryparams);
        return FromServiceResponse(serviceResponse);
    }
    [HttpGet]
    public async Task<ActionResult<RequestResponse<UserDTO>>> GetUserById([FromQuery] Guid id)
    {
        var serviceResponse = await _iUserService.GetByIdAsync(id);
        return FromServiceResponse(serviceResponse);
    }
    
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<RequestResponse<UserDTO>>> GetMyUserDetail()
    {
        var userClaims = await ExtractClaims();

        var user = await Mediator.Send(new TryGetAccountByEmailQuery(userClaims.Email));
        var serviceResponse = await _iUserService.GetMyUserDetailAsync(user);
        return FromServiceResponse(serviceResponse);
    }
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<RequestResponse>> UpdateUserDetail([FromBody] UpdateUserDTO input)
    {
        var userClaims = await ExtractClaims();

        var serviceResponse = await _iUserService.UpdateUserDetail(input, userClaims);
        return OkRequestResponse();
    }
    [HttpGet]
    public async Task<ActionResult<RequestResponse<UserDTO>>> GetUserByEmailVerifyCode([FromQuery] string emailVerifyCode)
    {
        var serviceResponse = await _iUserService.GetUserByEmailVerifyCodeAsync(emailVerifyCode);
        return FromServiceResponse(serviceResponse);
    }
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<RequestResponse>> SendEmailVerifyCode()
    {
        var userClaims = await ExtractClaims();
        var serviceResponse = await _iUserService.SendEmailVerifyCode(null, userClaims);
        return OkRequestResponse();
    }
    [HttpPost]
    public async Task<ActionResult<RequestResponse>> SendEmailVerifyCodeByVerifyCode(string emailVerifyCode)
    {
        var userClaims = await ExtractClaims();
        var serviceResponse = await _iUserService.SendEmailVerifyCode(emailVerifyCode, userClaims);
        return OkRequestResponse();
    }
    [HttpPost]
    public async Task<ActionResult<RequestResponse>> VerifyEmailVerifyCode(string emailVerifyCode)
    {
        var userClaims = await ExtractClaims();
        var serviceResponse = await _iUserService.VerifyEmailVerifyCode(emailVerifyCode, userClaims);
        return OkRequestResponse();
    }
    [HttpPost]
    public async Task<ActionResult<RequestResponse>> SendForgotPasswordEmailLink(string email)
    {
        var userClaims = await ExtractClaims();
        var serviceResponse = await _iUserService.SendForgotPasswordEmailLink(null,email, userClaims);
        return OkRequestResponse();
    }
    [HttpGet]
    public async Task<ActionResult<RequestResponse<UserDTO>>> GetUserByForgotPasswordEmailVerifyCode([FromQuery] string emailVerifyCode)
    {
        var serviceResponse = await _iUserService.GetUserByForgotPasswordEmailVerifyCodeAsync(emailVerifyCode);
        return FromServiceResponse(serviceResponse);
    }
    [HttpPost]
    public async Task<ActionResult<RequestResponse>> ChangePasswordByForgotPasswordLink(ChangePasswordByForgotPasswordDTO input)
    {
        var userClaims = await ExtractClaims();
        var serviceResponse = await _iUserService.ChangePasswordByForgotPasswordLink(input, userClaims);
        return FromServiceResponse(serviceResponse);
    }
}