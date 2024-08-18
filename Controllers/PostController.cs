using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Entities;
using Core.Enums;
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
    public class PostController : BaseController
    {
        private readonly IRepository _repository;
        public PostController(IMediator mediator, IRepository repository) : base(mediator)
        {
            _repository = repository;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddPost([FromBody] AddPostDTO input)
        {
            try
            {
                await _mediator.Send(new AddPostCommand(await ExtractClaims(), input));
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
        public async Task<ActionResult<RequestResponse<List<Post>>>> GetPosts([FromQuery] LanguageEnum Language)
        {
            var output = await _mediator.Send(new GetPostsQuery(Language));
            return Ok(output);

        }
        //[HttpGet]
        //public async Task<ActionResult<PagedResponse<List<PostTranslation>>>> GetPostTranslations([FromQuery] PaginationQueryParams pagination, GetPostTranslationsDTO input)
        //{

        //    var list = await _mediator.Send(new GetPostTranslationsQuery(input, pagination));
        //    return Ok(list);
        //    //return Ok(GetPostTranslationsDTO.FromObject(list));
        //}


    }
}
