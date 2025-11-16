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

namespace Infrastructure.CommandHandlers.VenueCommandHandlers
{


    public class AddVenueCommandHandler : IRequestHandler<AddVenueCommand, Venue>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddVenueCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<Venue> Handle(AddVenueCommand request, CancellationToken cancellationToken)
        {

            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));

            Venue VenueTmp = new Venue();
            //var userEmail = User.Claims.ToList().Where(x => x.Type == ClaimTypes.NameIdentifier).Select(x => x.Value).FirstOrDefault();
            //var user = await Mediator.Send(new TryGetAccountByEmailQuery(userEmail));

            var newVenueId = new Guid();
            if (!request.input.VenueId.HasValue) { 
                var newVenueInput = new Venue
                {
                    //VenueName = request.input.VenueName,
                    //VenueShortDesc = request.input.VenueShortDesc,
                    //VenueDesc = request.input.VenueDesc,
                    Lat = request.input.Lat,
                    Long = request.input.Long,
                    MapUrl = request.input.MapUrl,
                    CountyId = request.input.CountyId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = user.Id,
                    Deleted = false,
                };
                VenueTmp = await _repository.AddAsync(newVenueInput);
                newVenueId = VenueTmp.Id;
            }
            else
            {
                newVenueId = request.input.VenueId.Value;
            }
            var NewTranslationInput = new VenueTranslation
            {
                VenueId = newVenueId,
                VenueName = request.input.VenueName,
                VenueShortDesc = request.input.VenueShortDesc,
                VenueDesc = request.input.VenueDesc,
                LanguageCode = request.input.LanguageCode,
            };


            var NewTranslation = await _repository.AddAsync(NewTranslationInput);


            return VenueTmp;
        }
    }
}

