using System.Net;
using Core.Authorization;
using Core.BaseInterfaces;
using Core.Commands.AccountCommands;
using Core.Commands.RefreshTokenCommands;
using Core.DTOs;
using Core.Entities;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class AccountController : BaseController
{
    private readonly IRepository _repository;

    public AccountController(IMediator mediator, IRepository repository) : base(mediator)
    {
        _repository = repository;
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
    public async Task<ActionResult<RequestResponse>> Register([FromBody] RegisterUserDTO user)
    {
        try
        {
            var existingUser = await Mediator.Send(new TryGetAccountByEmailQuery(user.Email));

            if (existingUser != null)
            {
                return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Conflict, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
            }

            var newUser = new User
            {
                Name = user.Name,
                Email = user.Email,
                Password = PasswordUtils.HashPassword(user.Password),
                Roles = user.Roles
            };

            var userEntity = await _repository.AddAsync(newUser);

            return OkRequestResponse();
        }
        catch (ForbiddenException)
        {
            return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
        }
    }
}