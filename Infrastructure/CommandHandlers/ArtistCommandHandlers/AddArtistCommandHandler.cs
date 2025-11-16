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

namespace Infrastructure.CommandHandlers.ArtistCommandHandlers
{


    public class AddArtistCommandHandler : IRequestHandler<AddArtistCommand, Artist>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddArtistCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<Artist> Handle(AddArtistCommand request, CancellationToken cancellationToken)
        {
            //var (userClaims, input) = request;
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));


            Artist ArtistTmp = new Artist();
            //var userEmail = User.Claims.ToList().Where(x => x.Type == ClaimTypes.NameIdentifier).Select(x => x.Value).FirstOrDefault();
            //var user = await Mediator.Send(new TryGetAccountByEmailQuery(userEmail));

            var newArtistId = new Guid();

            if (!request.input.ArtistId.HasValue)
            {
                var newArtistInput = new Artist
                {
                    //ArtistName = request.input.ArtistName,
                    //ArtistDesc = request.input.ArtistDesc,
                    //ArtistShortDesc = request.input.ArtistShortDesc,
                    //ArtistPolicies = request.input.ArtistPolicies,
                    //HowToGetThere= request.input.HowToGetThere,
                    //VenueId = request.input.VenueId,
                    ArtistType = request.input.ArtistType,
                    Photo=request.input.Photo,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = user.Id,
                    Deleted = false,
                };
                ArtistTmp = await _repository.AddAsync(newArtistInput);
                newArtistId = ArtistTmp.Id;
            }
            else
            {
                newArtistId = request.input.ArtistId.Value;
            }



            var NewArtistTranslationInput = new ArtistTranslation
            {
                ArtistId = newArtistId,
                Name = request.input.Name,
               
                LanguageCode = request.input.LanguageCode,
            };


            var newArtistTranslation = await _repository.AddAsync(NewArtistTranslationInput);
            return ArtistTmp;
        }
    }
}

