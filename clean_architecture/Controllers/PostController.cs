using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Entities;
using Core.Enums;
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
    public class PostController : BaseController
    {
        private readonly IRepository _repository;
        private readonly IPostService _iPostService;
        private readonly IConfiguration _configuration;
        public PostController(IMediator mediator, IRepository repository, IPostService iPostService, IConfiguration configuration) : base(mediator)
        {
            _repository = repository;
            _iPostService = iPostService;
            _configuration = configuration;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> AddPost(AddPostDTO input)
        {
            var response = await _iPostService.AddPost(input, await ExtractClaims());

            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> UpdatePost(UpdatePostDTO input)
        {
            var response = await _iPostService.UpdatePost(input, await ExtractClaims());

            return response;
        }

        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<PostDTO>>>> GetPosts([FromQuery] PostQueryParams queryparams)
        {
            var serviceResponse = await _iPostService.GetAllAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PostDTO>>> GetDetail([FromQuery] Guid? id, [FromQuery] string? url, string? postType, LanguageEnum? language)
        {
            var serviceResponse = await _iPostService.GetDetailAsync(id, url, postType,language);
            return FromServiceResponse(serviceResponse);
        }
        [HttpPost]
        public async Task<IDictionary<string, ServiceResponse>> UpdateHits(UpdatePostHitsDTO input)
        {
            var responses = new Dictionary<String, ServiceResponse>();

            var response = await _iPostService.UpdateHits(input);
         
            return responses;
        }


    }
}
