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

namespace Infrastructure.CommandHandlers.CategoryCommandHandlers
{


    public class AddCategoryCommandHandler : IRequestHandler<AddCategoryCommand, Category>
    {
        private readonly IRepository _repository;
        private readonly IMediator Mediator;

        public AddCategoryCommandHandler(IRepository repository, IMediator mediator)
        {
            _repository = repository;
            Mediator = mediator;
        }

        public async Task<Category> Handle(AddCategoryCommand request, CancellationToken cancellationToken)
        {
            //var (userClaims, input) = request;
            var user = await Mediator.Send(new TryGetAccountByEmailQuery(request.User.Email));


            Category CategoryTmp = new Category();
            //var userEmail = User.Claims.ToList().Where(x => x.Type == ClaimTypes.NameIdentifier).Select(x => x.Value).FirstOrDefault();
            //var user = await Mediator.Send(new TryGetAccountByEmailQuery(userEmail));

            var newCategoryId = new Guid();

            if (!request.input.CategoryId.HasValue)
            {
                var newCategoryInput = new Category
                {
                    //CategoryName = request.input.CategoryName,
                    //CategoryDesc = request.input.CategoryDesc,
                    //CategoryShortDesc = request.input.CategoryShortDesc,
                    //CategoryPolicies = request.input.CategoryPolicies,
                    //HowToGetThere= request.input.HowToGetThere,
                    //VenueId = request.input.VenueId,
                    CategoryType = request.input.CategoryType,
                    CategoryParentId = request.input.CategoryParentId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = user.Id,
                    Deleted = false,
                };
                CategoryTmp = await _repository.AddAsync(newCategoryInput);
                newCategoryId = CategoryTmp.Id;
            }
            else
            {
                newCategoryId = request.input.CategoryId.Value;
            }



            var NewCategoryTranslationInput = new CategoryTranslation
            {
                CategoryId = newCategoryId,
                CategoryName = request.input.CategoryName,
                LanguageCode = request.input.LanguageCode,
            };


            var newCategoryTranslation = await _repository.AddAsync(NewCategoryTranslationInput);
            return CategoryTmp;
        }
    }
}

