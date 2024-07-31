using Core.BaseInterfaces;
using Core.Commands;
using Core.DTOs;
using Core.Entities;
using Core.Errors;
using Core.Queries;
using Core.Queries.AcademicUserQueries;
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
    public class CategoryController : BaseController
    {
        private readonly IRepository _repository;
        public CategoryController(IMediator mediator, IRepository repository) : base(mediator)
        {
            _repository = repository;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RequestResponse>> AddCategory([FromBody] AddCategoryDTO input)
        {
            try
            {
                await _mediator.Send(new AddCategoryCommand(await ExtractClaims(), input));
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


            //    var newCategory = new Category
            //    {
            //        CategoryName = input.CategoryName,

            //    };

            //    var output = await _repository.AddAsync(newCategory);

            //    return OkRequestResponse();
            //}
            //catch (ForbiddenException)
            //{
            //    return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
            //}

        }

        //[Authorize]
        [HttpGet]
        public async Task<ActionResult<RequestResponse>> GetCategories(GetCategoriesDTO input)
        {
            try
            {
                var output = await _mediator.Send(new GetCategoriesQuery(input));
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


            //    var newCategory = new Category
            //    {
            //        CategoryName = input.CategoryName,

            //    };

            //    var output = await _repository.AddAsync(newCategory);

            //    return OkRequestResponse();
            //}
            //catch (ForbiddenException)
            //{
            //    return ErrorMessageResult(new ErrorMessage(HttpStatusCode.Forbidden, "A user with the provided e-mail address already exists in the platform.", ErrorCodes.CompanyUserAlreadyExists));
            //}

        }

        [HttpGet]
        public async Task<ActionResult<RequestResponse>> GetCategoryTranslations(GetCategoryTranslationsDTO input)
        {
            try
            {
                var output = await _mediator.Send(new GetCategoryTranslationsQuery(input));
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
