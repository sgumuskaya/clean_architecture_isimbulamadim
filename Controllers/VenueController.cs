using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Errors;
using Core.Queries;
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
    public class VenueController : BaseController
    {
        private readonly IRepository _repository;
        public VenueController(IMediator mediator, IRepository repository) : base(mediator)
        {
            _repository = repository;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddVenue([FromBody] AddVenueDTO input)
        {
            try
            {
                await _mediator.Send(new AddVenueCommand(await ExtractClaims(), input));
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
        //[Authorize]
        [HttpGet]
        public async Task<ActionResult<RequestResponse>> GetVenues(GetVenuesDTO input)
        {
            try
            {
                var output = await _mediator.Send(new GetVenuesQuery(input));
                return Ok(output);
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
        public async Task<ActionResult<PagedResponse<GetVenueTranslationsDTO>>> GetVenueTranslations([FromQuery] PaginationQueryParams pagination, GetVenueTranslationsDTO input)
        {

            var list = await _mediator.Send(new GetVenueTranslationsQuery(input, pagination));
            return Ok(list);
            //return Ok(GetVenueTranslationsDTO.FromObject(list));
        }
        //[HttpGet]
        //public async Task<ActionResult<RequestResponse>> GetVenueTranslations(GetVenueTranslationsDTO input)
        //{
        //    try
        //    {
        //        var output = await _mediator.Send(new GetVenueTranslationsQuery(input));
        //        return Ok(output);
        //    }
        //    catch (NotFoundException ex)
        //    {
        //        return NotFound(ex.Message);
        //    }
        //    catch (ForbiddenException)
        //    {
        //        return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "En error occured.", ErrorCodes.BadRequest));
        //    }
        //    return OkRequestResponse();



        //}
        
    }
}
