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

namespace Infrastructure.CommandHandlers.BookCommandHandlers
{


    public class AddBookCommandHandler : IRequestHandler<AddBookCommand, Book>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddBookCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<Book> Handle(AddBookCommand request, CancellationToken cancellationToken)
        {
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));
            if (!user.Roles.Contains(Role.Admin))
            {
                throw new ForbiddenException($"Forbidden!");
            }

            var newBookInput = new Book
            {
                IsFree=request.input.Isfree,
                AuthorName=request.input.AuthorName,
                BookTitlePosition = request.input.BookTitlePosition,
                AuthorNamePosition = request.input.AuthorNamePosition,
                ProjectId = request.input.ProjectId,
                BookVersionType = request.input.BookVersionType,
                BookType = request.input.BookType,
                BookTitle = request.input.BookTitle,
                BookDesc = request.input.BookDesc,
                Guid = request.input.Guid,
                Status = request.input.Status,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user.Id,
                IpAddress = request.input.IpAddress,
                Deleted = false,
            };
            var newRecord = await _repository.AddAsync(newBookInput);

            return newRecord;
        }
    }
}

