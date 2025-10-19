using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Errors;
using Core.Queries;
using Core.QueryParams;
using Core.Responses;
using Core.ServiceInterfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SchoolController : BaseController
    {
        //private readonly IRepository _repository;
        private readonly ISchoolService _iSchoolService;
        public SchoolController(IMediator mediator, ISchoolService iSchoolService) : base(mediator)
        {
            _iSchoolService = iSchoolService;
        }
        //public SchoolController(IMediator mediator, IRepository repository) : base(mediator)
        ////{
        ////    _repository = repository;
        ////}
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> GenerateNewInviteCode([FromBody] GenerateNewInviteCodeDTO input)
        {
            try
            {
                var output = await Mediator.Send(new GenerateNewInviteCodeCommand(await ExtractClaims(), input));
                return Ok(output);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }

            return OkRequestResponse();

        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddSchool([FromBody] AddSchoolDTO input)
        {
            try
            {
                await Mediator.Send(new AddSchoolCommand(await ExtractClaims(), input));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ForbiddenException)
            {
                return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "En error occured.", ErrorCodes.BadRequest));
            }
            return OkRequestResponse();
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<SchoolDTO>>>> GetSchools([FromQuery] SchoolQueryParams queryparams)
        {
            var serviceResponse = await _iSchoolService.GetAllSchoolsAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RequestResponse<SchoolDTO>>> GetById(Guid id)
        {
            var serviceResponse = await _iSchoolService.GetByIdAsync(id);
            return FromServiceResponse(serviceResponse);
        }
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddClassRoom([FromBody] AddClassRoomDTO input)
        {
            try
            {
                await Mediator.Send(new AddClassRoomCommand(await ExtractClaims(), input));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ForbiddenException)
            {
                return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "En error occured.", ErrorCodes.BadRequest));
            }
            return OkRequestResponse();
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<ClassRoomDTO>>>> GetClassRooms([FromQuery] ClassRoomQueryParams queryparams)
        {
            var serviceResponse = await _iSchoolService.GetAllClassRoomsAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
    }
}
