using Core.ServiceInterfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController : BaseController
    {
        private readonly IBookService _iBookService;
        public UserController(IMediator mediator, IBookService iBookService) : base(mediator)
        {
            _iBookService = iBookService;
        }
    }
}
