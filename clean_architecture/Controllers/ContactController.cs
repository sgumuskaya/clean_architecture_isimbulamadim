using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Errors;
using Core.QueryParams;
using Core.Responses;
using Core.ServiceInterfaces;
using Infrastructure.Services.PostServices;

//using Infrastructure.Services.ContactServices;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ContactController : BaseController
    {
        private readonly IRepository _repository;
        private readonly IContactService _iContactService;
        private readonly IConfiguration _configuration;
        public ContactController(IMediator mediator, IRepository repository, IContactService iContactService, IConfiguration configuration) : base(mediator)
        {
            _repository = repository;
            _iContactService = iContactService;
            _configuration = configuration;
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<ContactDTO>>>> GetContacts([FromQuery] ContactQueryParams queryparams)
        {
            var serviceResponse = await _iContactService.GetAllAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<RequestResponse<ContactDTO>>> GetDetail([FromQuery] Guid id)
        {
            var serviceResponse = await _iContactService.GetDetailAsync(id);
            return FromServiceResponse(serviceResponse);
        }
        //[Authorize]
        [HttpPost]
        public async Task<ServiceResponse> AddContact([FromBody] AddContactDTO input)
        {

            var response = await _iContactService.AddContact(input, await ExtractClaims());

            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<IDictionary<string, ServiceResponse>> UpdateReadStatus(UpdateContactReadStatusDTO input)
        {
            var responses = new Dictionary<String, ServiceResponse>();

            var response = await _iContactService.UpdateReadStatus(input);
            //responses.Add(nameof(IQuestionAnswerService), response);
            return responses;
        }
        [Authorize]
        [HttpPost]
        public async Task<IDictionary<string, ServiceResponse>> UpdateContact(UpdateContactDTO input)
        {
            var responses = new Dictionary<String, ServiceResponse>();

            var response = await _iContactService.UpdateContact(input);
            //responses.Add(nameof(IQuestionAnswerService), response);
            return responses;
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<RequestResponse<string>>> GetExcelContacs([FromQuery] ContactQueryParams queryparams)
        {
            var serviceResponse = await _iContactService.ExcelAllAsync(queryparams, _configuration);
            return FromServiceResponse(serviceResponse);
        }
    }
}
