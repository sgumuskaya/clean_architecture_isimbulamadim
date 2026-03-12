using Core.BaseEntities;
using Core.BaseInterfaces;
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
    public class CommentController : BaseController
    {
        private readonly IRepository _repository;
        private readonly ICommentService _iCommentService;
        private readonly IConfiguration _configuration;
        public CommentController(IMediator mediator, IRepository repository, ICommentService iCommentService, IConfiguration configuration) : base(mediator)
        {
            _repository = repository;
            _iCommentService = iCommentService;
            _configuration = configuration;
        }
        
        //[Authorize]
        [HttpPost]
        public async Task<ServiceResponse> AddComment(AddCommentDTO input)
        {
            var response = await _iCommentService.AddComment(input, await ExtractClaims());

            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> UpdateComment(UpdateCommentDTO input)
        {
            var response = await _iCommentService.UpdateComment(input, await ExtractClaims());
            return response;
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<CommentDTO>>>> GetComments([FromQuery] CommentQueryParams queryparams)
        {
            var serviceResponse = await _iCommentService.GetCommentsAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<CommentDTO>>> GetCommentDetail([FromQuery] Guid id)
        {
            var serviceResponse = await _iCommentService.GetCommentDetailAsync(id);
            return FromServiceResponse(serviceResponse);
        }
    }
}
