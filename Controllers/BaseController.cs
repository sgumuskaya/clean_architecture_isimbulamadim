using Core.Authorization;
using Core.Errors;
using Core.Queries.AcademicUserQueries;
using Core.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected readonly IMediator _mediator;
        private UserClaims _userClaims;
        protected BaseController(IMediator mediator) => _mediator = mediator;

        protected async Task<UserClaims> ExtractClaims()
        {
            // Adaptation for tests to work using controllers as user built with the other ExtractClaims method
            if (_userClaims == null || _userClaims.Roles == null || _userClaims.Roles.Count == 0)
            {
                var enumerable = User.Claims.ToList();
                var userEmail = enumerable.Where(x => x.Type == ClaimTypes.NameIdentifier).Select(x => x.Value).FirstOrDefault();
                var role = enumerable.Where(x => x.Type == ClaimTypes.Role).Select(x => (UserRoles)Enum.Parse(typeof(UserRoles), x.Value, true)).FirstOrDefault();
                var roles = await _mediator.Send(new GetRolesForUserQuery(userEmail));
                _userClaims = new(userEmail, role, roles);

            }

            return _userClaims;
        }
        protected ActionResult<RequestResponse> ErrorMessageResult(ServerException serverException)
        {
            return StatusCode((int)serverException.Status,
                RequestResponse.FromError(ErrorMessage.FromException(serverException)));
        }

        protected ActionResult<RequestResponse> ErrorMessageResult(ErrorMessage errorMessage)
        {
            return StatusCode((int)(errorMessage?.Status ?? HttpStatusCode.InternalServerError),
                RequestResponse.FromError(errorMessage));
        }

        protected ActionResult<RequestResponse<T>> ErrorMessageResult<T>(ErrorMessage errorMessage) where T : class
        {
            return StatusCode((int)(errorMessage?.Status ?? HttpStatusCode.InternalServerError),
                RequestResponse<T>.FromError(errorMessage));
        }

        protected ActionResult<RequestResponse> FromServiceResponse(ServiceResponse response)
        {
            return response.IsOk ? Ok(RequestResponse.OkRequestResponse) : ErrorMessageResult(response.Error);
        }

        protected ActionResult<RequestResponse<T>> FromServiceResponse<T>(ServiceResponse<T> response) where T : class
        {
            return response.IsOk
                ? Ok(RequestResponse<T>.FromServiceResponse(response))
                : ErrorMessageResult<T>(response.Error);
        }

        protected ActionResult<RequestResponse> OkRequestResponse()
        {
            return Ok(RequestResponse.OkRequestResponse);
        }
    }
}
