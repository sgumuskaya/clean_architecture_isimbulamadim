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

namespace Infrastructure.CommandHandlers.EventSponsorCommandHandlers
{


    public class AddEventSponsorCommandHandler : IRequestHandler<AddEventSponsorCommand, EventSponsor>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddEventSponsorCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<EventSponsor> Handle(AddEventSponsorCommand request, CancellationToken cancellationToken)
        {
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));

            var NewEventSponsorInput = new EventSponsor
            {
                EventId = request.input.EventId,
                SponsorId = request.input.SponsorId,
                EventSponsorshipType = request.input.EventSponsorshipType,
                
            };

            var newEventSponsor = await _repository.AddAsync(NewEventSponsorInput);
            return newEventSponsor;
        }
    }
}

