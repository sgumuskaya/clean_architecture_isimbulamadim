using Core.BaseInterfaces;
using Core.Commands;

//using Core.Commands.NotificationCommands;
using Core.Entities;
//using Core.Entities.DSEP;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.CommandHandlers.BookPageCommandHandlers
{


    public class AddBookPageCommandHandler : IRequestHandler<AddBookPageCommand, BookPage>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddBookPageCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<BookPage> Handle(AddBookPageCommand request, CancellationToken cancellationToken)
        {
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));
            if (!user.Roles.Contains(Role.Admin))
            {
                throw new ForbiddenException($"Forbidden!");
            }

            var newBookPageInput = new BookPage
            {
                PageParentId = request.input.PageParentId,
                BookId = request.input.BookId,
                PageNumber = request.input.PageNumber,
                TextContentPosition = request.input.TextContentPosition,
                TextContent = request.input.TextContent,
                Image = request.input.Image,
                Status = StatusEnum.Active,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user.Id,
                UserId=user.Id,
                IpAddress = request.input.IpAddress,
                Deleted = false,
            };
            var newRecord = await _repository.AddAsync(newBookPageInput);

            return newRecord;
        }
    }
}

