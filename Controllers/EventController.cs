using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Entities;
using Core.Errors;
using Core.Queries;
using Core.Queries.AcademicUserQueries;
using Core.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EventController : BaseController
    {
        private readonly IRepository _repository;
        public EventController(IMediator mediator, IRepository repository) : base(mediator)
        {
            _repository = repository;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddEvent([FromBody] AddEventDTO input)
        {
            try
            {
                await _mediator.Send(new AddEventCommand(await ExtractClaims(), input));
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

            //try
            //{
                

            //    var newEvent = new Event
            //    {
            //        EventName = input.EventName,
                   
            //    };

            //    var output = await _repository.AddAsync(newEvent);

            //    return OkRequestResponse();
            //}
            //catch (ForbiddenException)
            //{
            //    return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
            //}

        }

        //[Authorize]
        [HttpGet]
        public async Task<ActionResult<RequestResponse>> GetEvents([FromQuery] GetEventsDTO input)
        {
            try
            {
                var output = await _mediator.Send(new GetEventsQuery(input));
                return Ok(output);
            }
            catch (ForbiddenException)
            {
                return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "En error occured.", ErrorCodes.BadRequest));
            }
            return OkRequestResponse();

            //try
            //{


            //    var newEvent = new Event
            //    {
            //        EventName = input.EventName,

            //    };

            //    var output = await _repository.AddAsync(newEvent);

            //    return OkRequestResponse();
            //}
            //catch (ForbiddenException)
            //{
            //    return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
            //}

        }

        //[Authorize]
        [HttpGet]
        public async Task<ActionResult<PagedResponse<GetEventTranslationsDTO>>> GetEventTranslations([FromQuery] PaginationQueryParams pagination, GetEventTranslationsDTO input)
        {

            var list = await _mediator.Send(new GetEventTranslationsQuery(input, pagination));
            return Ok(list);
            //return Ok(GetEventTranslationsDTO.FromObject(list));
        }

        
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddEventSponsor([FromBody] AddEventSponsorDTO input)
        {
            try
            {
                await _mediator.Send(new AddEventSponsorCommand(await ExtractClaims(), input));
            }
            catch (ForbiddenException)
            {
                return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "En error occured.", ErrorCodes.BadRequest));
            }
            return OkRequestResponse();
        }
        [HttpGet]
        public async Task<ActionResult<PagedResponse<GetEventSponsorsDTO>>> GetEventSponsors([FromQuery] GetEventSponsorsDTO input)
        {

            var list = await _mediator.Send(new GetEventSponsorsQuery(input));
            return Ok(list);
            //return Ok(GetEventSponsorTranslationsDTO.FromObject(list));
        }

    }
}
