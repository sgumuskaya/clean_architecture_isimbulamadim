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

namespace Infrastructure.CommandHandlers.CountyCommandHandlers
{


    public class AddCountyCommandHandler : IRequestHandler<AddCountyCommand, County>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddCountyCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<County> Handle(AddCountyCommand request, CancellationToken cancellationToken)
        {
            //var (userClaims, input) = request;
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));


            County CountyTmp = new County();
            //var userEmail = User.Claims.ToList().Where(x => x.Type == ClaimTypes.NameIdentifier).Select(x => x.Value).FirstOrDefault();
            //var user = await Mediator.Send(new TryGetAccountByEmailQuery(userEmail));

            var newCountyId = new Guid();

            if (!request.input.CountyId.HasValue)
            {
                var newCountyInput = new County
                {
                    //CountyName = request.input.CountyName,
                    //CountyDesc = request.input.CountyDesc,
                    //CountyShortDesc = request.input.CountyShortDesc,
                    //CountyPolicies = request.input.CountyPolicies,
                    //HowToGetThere= request.input.HowToGetThere,
                    //VenueId = request.input.VenueId,
                    CountyType=request.input.CountyType,
                    CountyParentId=request.input.CountyParentId,    
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = user.Id,
                    Deleted = false,
                };
                CountyTmp = await _repository.AddAsync(newCountyInput);
                newCountyId = CountyTmp.Id;
            }
            else
            {
                newCountyId = request.input.CountyId.Value;
            }



            var NewCountyTranslationInput = new CountyTranslation
            {
                CountyId = newCountyId,
                CountyName = request.input.CountyName,
                LanguageCode = request.input.LanguageCode,
            };


            var newCountyTranslation = await _repository.AddAsync(NewCountyTranslationInput);
            return CountyTmp;
        }
    }
}

