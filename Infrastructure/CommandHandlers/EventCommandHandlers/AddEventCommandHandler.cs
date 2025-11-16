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

namespace Infrastructure.CommandHandlers.EventCommandHandlers
{


    public class AddEventCommandHandler : IRequestHandler<AddEventCommand, Event>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddEventCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<Event> Handle(AddEventCommand request, CancellationToken cancellationToken)
        {
            //var (userClaims, input) = request;
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));


            Event eventTmp = new Event();
            //var userEmail = User.Claims.ToList().Where(x => x.Type == ClaimTypes.NameIdentifier).Select(x => x.Value).FirstOrDefault();
            //var user = await Mediator.Send(new TryGetAccountByEmailQuery(userEmail));

            var newEventId = new Guid();
        
            if (!request.input.EventId.HasValue)
            {
                var newEventInput = new Event
                {
                    //EventName = request.input.EventName,
                    //EventDesc = request.input.EventDesc,
                    //EventShortDesc = request.input.EventShortDesc,
                    //EventPolicies = request.input.EventPolicies,
                    //HowToGetThere= request.input.HowToGetThere,
                    VenueId = request.input.VenueId,
                    ArtistId = request.input.ArtistId,
                    CategoryId = request.input.CategoryId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = user.Id,
                    Deleted = false,
                };
                eventTmp = await _repository.AddAsync(newEventInput);
                newEventId = eventTmp.Id;
            }
            else
            {
                newEventId= request.input.EventId.Value;
            }
            
            

            var NewEventTranslationInput = new EventTranslation
            {
                EventId = newEventId,
                EventName = request.input.EventName,
                EventDesc = request.input.EventDesc,
                EventShortDesc = request.input.EventShortDesc,
                EventPolicies = request.input.EventPolicies,
                HowToGetThere = request.input.HowToGetThere,
                LanguageCode = request.input.LanguageCode,
            };


            var newEventTranslation= await _repository.AddAsync(NewEventTranslationInput);
            return eventTmp;
        }
    }
}

