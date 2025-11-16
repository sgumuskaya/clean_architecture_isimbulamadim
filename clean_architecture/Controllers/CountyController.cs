using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Entities;
using Core.Errors;
using Core.Queries;
using Core.Queries.AcademicUserQueries;
using Core.QueryParams;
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
    public class CountyController : BaseController
    {
        private readonly IRepository _repository;
        public CountyController(IMediator mediator, IRepository repository) : base(mediator)
        {
            _repository = repository;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddCounty([FromBody] AddCountyDTO input)
        {
            try
            {
                await Mediator.Send(new AddCountyCommand(await ExtractClaims(), input));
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

            //try
            //{


            //    var newCounty = new County
            //    {
            //        CountyName = input.CountyName,

            //    };

            //    var output = await _repository.AddAsync(newCounty);

            //    return OkRequestResponse();
            //}
            //catch (ForbiddenException)
            //{
            //    return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
            //}

        }

        //[Authorize]
        [HttpGet]
        public async Task<ActionResult<RequestResponse>> GetCounties(GetCountiesDTO input)
        {
            try
            {
                var output = await Mediator.Send(new GetCountiesQuery(input));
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

            //try
            //{


            //    var newCounty = new County
            //    {
            //        CountyName = input.CountyName,

            //    };

            //    var output = await _repository.AddAsync(newCounty);

            //    return OkRequestResponse();
            //}
            //catch (ForbiddenException)
            //{
            //    return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
            //}

        }

        [HttpGet]
        public async Task<ActionResult<RequestResponse>> GetCountyTranslationsOld([FromQuery] GetCountyTranslationsDTO input)
        {
            try
            {
                var output = await Mediator.Send(new GetCountyTranslationsQuery(input));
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
       
    }
}
