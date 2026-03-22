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
    public class NameController : BaseController
    {
        private readonly IRepository _repository;
        private readonly INameService _iNameService;
        private readonly IConfiguration _configuration;
        public NameController(IMediator mediator, IRepository repository, INameService iNameService, IConfiguration configuration) : base(mediator)
        {
            _repository = repository;
            _iNameService = iNameService;
            _configuration = configuration;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> AddName(AddNameDTO input)
        {
            var response = await _iNameService.AddName(input, await ExtractClaims());

            return response;
        }
        //[Authorize]
        //[HttpPost]
        //public async Task<ServiceResponse> UpdateName(UpdateNameDTO input)
        //{
        //    var response = await _iNameService.UpdateName(input, await ExtractClaims());

        //    return response;
        //}

        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<NameDTO>>>> GetNames([FromQuery] NameQueryParams queryparams)
        {
            var serviceResponse = await _iNameService.GetAllAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<NameDetailDTO>>> GetDetail([FromQuery] Guid? id, [FromQuery] string? url)
        {
            var serviceResponse = await _iNameService.GetDetailAsync(id, url);
            return FromServiceResponse(serviceResponse);
        }
        [HttpPost]
        public async Task<IDictionary<string, ServiceResponse>> UpdateViewCounts(UpdateNameViewCountsDTO input)
        {
            var responses = new Dictionary<String, ServiceResponse>();

            var response = await _iNameService.UpdateViewCounts(input);

            return responses;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse<NameDTO>> UpdateName(UpdateNameDTO input)
        {
            var response = await _iNameService.UpdateName(input, await ExtractClaims());

            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> AddFamousPerson(AddFamousPersonDTO input)
        {
            var response = await _iNameService.AddFamousPerson(input, await ExtractClaims());

            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> UpdateFamousPerson(UpdateFamousPersonDTO input)
        {
            var response = await _iNameService.UpdateFamousPerson(input, await ExtractClaims());
            return response;
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<FamousPersonDTO>>>> GetFamousPersons([FromQuery] FamousPersonQueryParams queryparams)
        {
            var serviceResponse = await _iNameService.GetFamousPersonsAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<FamousPersonDTO>>> GetFamousPersonDetail([FromQuery] Guid id)
        {
            var serviceResponse = await _iNameService.GetFamousPersonDetailAsync(id);
            return FromServiceResponse(serviceResponse);
        }
    }
}
