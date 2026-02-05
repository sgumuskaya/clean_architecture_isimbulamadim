using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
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
    public class BookController : BaseController
    {
        //private readonly IRepository _repository;
        private readonly IBookService _iBookService;
        private readonly IConfiguration _configuration;
        public BookController(IMediator mediator, IBookService iBookService, IConfiguration configuration) : base(mediator)
        {
            _iBookService = iBookService;
            _configuration = configuration;
        }
        //public BookController(IMediator mediator, IRepository repository) : base(mediator)
        //{
        //    _repository = repository;
        //}
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> InsertBookTemplate(AddBookDTO input)
        {
            var response = await _iBookService.InsertBookTemplate(input, _configuration, await ExtractClaims());
            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> UpdateBookTemplate(UpdateBookDTO input)
        {
            var response = await _iBookService.UpdateBookTemplate(input, await ExtractClaims());
            return response;
        }
        //[Authorize]
        //[HttpPost]
        //public async Task<ActionResult<RequestResponse>> UpdateBook([FromBody] UpdateBookDTO input)
        //{
        //    try
        //    {
        //        await Mediator.Send(new UpdateBookCommand(await ExtractClaims(), input));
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
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddBookPage([FromBody] AddBookPageDTO input)
        {
            try
            {
                await Mediator.Send(new AddBookPageCommand(await ExtractClaims(), input));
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
        public async Task<ActionResult<RequestResponse<PagedResponse<BookDTO>>>> GetBooks([FromQuery] BookQueryParams queryparams)
        {
            var serviceResponse = await _iBookService.GetAllBooksAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<CountyDTO>>>> GetAllCounties([FromQuery] CountyQueryParams queryparams)
        {
            var serviceResponse = await _iBookService.GetAllCountiesAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RequestResponse<BookDetailDTO>>> GetById(Guid id)
        {
            var serviceResponse = await _iBookService.GetByIdAsync(id);
            return FromServiceResponse(serviceResponse);
        }

        [HttpPost]
        public async Task<IDictionary<string, ServiceResponse>> SeedCountiesAsync()
        {
            var responses = new Dictionary<String, ServiceResponse>();

            var response = await _iBookService.SeedCountiesAsync();
            return responses;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> UpdateBookPageTemplate(UpdateBookPageTemplateDTO input)
        {
            var response = await _iBookService.UpdateBookPageTemplate(input, _configuration, await ExtractClaims());
            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> InsertBookPageTemplate(InsertBookPageTemplateDTO input)
        {
            var response = await _iBookService.InsertBookPageTemplate(input, _configuration, await ExtractClaims());
            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> UpdateBookCoverPageTemplate(UpdateBookCoverPageTemplateDTO input)
        {
            var response = await _iBookService.UpdateBookCoverPageTemplate(input, _configuration, await ExtractClaims());
            return response;
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RequestResponse<BookPageDTO>>> GetBookPageById(Guid id)
        {
            var serviceResponse = await _iBookService.GetBookPageByIdAsync(id);
            return FromServiceResponse(serviceResponse);
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> AddAsset(AddAssetDTO input)
        {
            var response = await _iBookService.AddAsset(input, _configuration, await ExtractClaims());
            return response;
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> DeleteAsset(DeleteAssetDTO input)
        {
            var response = await _iBookService.DeleteAsset(input, _configuration, await ExtractClaims());
            return response;
        }
        [HttpGet]
        public async Task<ActionResult<RequestResponse<PagedResponse<AssetDTO>>>> GetAssets([FromQuery] AssetQueryParams queryparams)
        {
            var serviceResponse = await _iBookService.GetAssetsAsync(queryparams);
            return FromServiceResponse(serviceResponse);
        }
        [Authorize]
        [HttpPost]
        public async Task<ServiceResponse> UpdateAssets(UpdateAssetsContainerDTO input)
        {
            var response = await _iBookService.UpdateAssets(input, _configuration, await ExtractClaims());
            return response;
        }
    }
}
