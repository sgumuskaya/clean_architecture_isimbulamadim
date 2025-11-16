using Core.BaseInterfaces;
using Core.Commands;

//using Core.Commands.NotificationCommands;
using Core.Entities;
//using Core.Entities.DSEP;
using Core.Errors;
using Core.Queries;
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


    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, Book>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public UpdateBookCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<Book> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));
            if (!user.Roles.Contains(Role.Admin))
            {
                throw new ForbiddenException($"Forbidden!");
            }

            var output = await Mediator.Send(new GetBookByIdQuery(request.input.Id));
            if (output == null)
            {
                throw new NotFoundException("Not Found!");
            }
            output.IsFree = request.input.Isfree;
            output.AuthorName = request.input.AuthorName;
            output.BookTitlePosition = request.input.BookTitlePosition;
            output.AuthorNamePosition = request.input.AuthorNamePosition;
            output.ProjectId = request.input.ProjectId;
            output.BookVersionType = request.input.BookVersionType;
            output.BookTitle = request.input.BookTitle;
            output.BookDesc = request.input.BookDesc;
            output.Guid = request.input.Guid;
            output.Status = request.input.Status;
            output.UpdatedBy = user.Id;
            output.UpdatedAt = DateTime.UtcNow;
            
            await _repository.UpdateAsync(output);

            return output;
        }
    }
}

