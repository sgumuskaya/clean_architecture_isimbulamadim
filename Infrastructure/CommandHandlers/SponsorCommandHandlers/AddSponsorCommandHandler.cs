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

namespace Infrastructure.CommandHandlers.SponsorCommandHandlers
{


    public class AddSponsorCommandHandler : IRequestHandler<AddSponsorCommand, Sponsor>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddSponsorCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<Sponsor> Handle(AddSponsorCommand request, CancellationToken cancellationToken)
        {

            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));

            Sponsor SponsorTmp = new Sponsor();
            //var userEmail = User.Claims.ToList().Where(x => x.Type == ClaimTypes.NameIdentifier).Select(x => x.Value).FirstOrDefault();
            //var user = await Mediator.Send(new TryGetAccountByEmailQuery(userEmail));

            var newSponsorId = new Guid();
            if (!request.input.SponsorId.HasValue)
            {
                var newSponsorInput = new Sponsor
                {
                    SponsorType = request.input.SponsorType,
                    CountyId = request.input.CountyId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = user.Id,
                    Deleted = false,
                };
                SponsorTmp = await _repository.AddAsync(newSponsorInput);
                newSponsorId = SponsorTmp.Id;
            }
            else
            {
                newSponsorId = request.input.SponsorId.Value;
            }
            var NewTranslationInput = new SponsorTranslation
            {
                SponsorId = newSponsorId,
                SponsorName = request.input.SponsorName,
                SponsorShortDesc = request.input.SponsorShortDesc,
                SponsorDesc = request.input.SponsorDesc,
                Logo = request.input.Logo,
                LanguageCode = request.input.LanguageCode,
            };


            var NewTranslation = await _repository.AddAsync(NewTranslationInput);


            return SponsorTmp;
        }
    }
}

