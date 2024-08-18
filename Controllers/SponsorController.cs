using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Entities;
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
    public class SponsorController : BaseController
    {
        private readonly IRepository _repository;
        public SponsorController(IMediator mediator, IRepository repository) : base(mediator)
        {
            _repository = repository;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddSponsor([FromBody] AddSponsorDTO input)
        {
            try
            {
                await _mediator.Send(new AddSponsorCommand(await ExtractClaims(), input));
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
        public async Task<ActionResult<RequestResponse<List<Sponsor>>>> GetSponsors(GetSponsorsDTO input)
        {
            var output = await _mediator.Send(new GetSponsorsQuery(input));
            return Ok(output);

        }
        [HttpGet]
        public async Task<ActionResult<PagedResponse<List<SponsorTranslation>>>> GetSponsorTranslations([FromQuery] PaginationQueryParams pagination, GetSponsorTranslationsDTO input)
        {

            var list = await _mediator.Send(new GetSponsorTranslationsQuery(input, pagination));
            return Ok(list);
            //return Ok(GetSponsorTranslationsDTO.FromObject(list));
        }


    }
}
