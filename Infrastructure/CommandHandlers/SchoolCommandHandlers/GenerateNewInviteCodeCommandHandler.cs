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

namespace Infrastructure.CommandHandlers.SchoolCommandHandlers
{
    public class GenerateNewInviteCodeCommandHandler : IRequestHandler<GenerateNewInviteCodeCommand, string>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public GenerateNewInviteCodeCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<string> Handle(GenerateNewInviteCodeCommand request, CancellationToken cancellationToken)
        {

            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));

            int length = 6;
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            StringBuilder result = new StringBuilder(length);
            Random random = new Random();

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(chars.Length);
                result.Append(chars[index]);
            }

            return result.ToString();
        }
    }
}

