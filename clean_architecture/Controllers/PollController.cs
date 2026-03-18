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
    public class PollController : BaseController
    {
        private readonly IRepository _repository;
        private readonly IPollService _iPollService;
        private readonly IConfiguration _configuration;
        public PollController(IMediator mediator, IRepository repository, IPollService iPollService, IConfiguration configuration) : base(mediator)
        {
            _repository = repository;
            _iPollService = iPollService;
            _configuration = configuration;
        }

        //[Authorize]
        [HttpPost]
        public async Task<ServiceResponse> AddPoll(AddPollDTO input)
        {
            var response = await _iPollService.AddPoll(input, await ExtractClaims());

            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> UpdatePoll(UpdatePollDTO input)
        {
            var response = await _iPollService.UpdatePoll(input, await ExtractClaims());
            return response;
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<PollDTO>>>> GetPolls([FromQuery] PollQueryParams queryparams)
        {
            var serviceResponse = await _iPollService.GetPollsAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PollDTO>>> GetPollDetail([FromQuery] Guid id)
        {
            var serviceResponse = await _iPollService.GetPollDetailAsync(id);
            return FromServiceResponse(serviceResponse);
        }
        [HttpPost]
        public async Task<ServiceResponse> AddPollVote(AddPollVoteDTO input)
        {
            var response = await _iPollService.AddPollVote(input, await ExtractClaims());

            return response;
        }
    }
}
