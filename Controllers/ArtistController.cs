using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Errors;
using Core.Queries;
using Core.Responses;
using Infrastructure.QueryHandlers.ArtistTranslationQueryHandlers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ArtistController  : BaseController
    {
        private readonly IRepository _repository;
        public ArtistController(IMediator mediator, IRepository repository) : base(mediator)
        {
            _repository = repository;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddArtist([FromBody] AddArtistDTO input)
        {
            try
            {
                await _mediator.Send(new AddArtistCommand(await ExtractClaims(), input));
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
        public async Task<ActionResult<RequestResponse>> GetArtists(GetArtistsDTO input)
        {
            try
            {
                var output = await _mediator.Send(new GetArtistsQuery(input));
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
        public async Task<ActionResult<PagedResponse<GetArtistTranslationsDTO>>> GetArtistTranslations([FromQuery] PaginationQueryParams pagination, GetArtistTranslationsDTO input)
        {

            var list = await _mediator.Send(new GetArtistTranslationsQuery(input, pagination));
            return Ok(list);
            //return Ok(GetArtistTranslationsDTO.FromObject(list));
        }
    }
}
