using Core.BaseInterfaces;
using Core.DTOs;
using Core.Entities;
using Core.Queries;
using Core.Queries.AccountQueries;
using Core.Specifications.AccountSpecifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Core.Enums;
using System.Security.Cryptography.X509Certificates;

namespace Infrastructure.QueryHandlers.CategoryTranslationQueryHandlers;
public class GetCategoryTranslationsQueryHandler : IRequestHandler<GetCategoryTranslationsQuery, List<CategoryTranslation>>
{
    private readonly IRepository _repository;

    public GetCategoryTranslationsQueryHandler(IRepository repository) => _repository = repository;

    public async Task<List<CategoryTranslation>> Handle(GetCategoryTranslationsQuery request, CancellationToken cancellationToken)
    {
        //var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

        //return user;


        var list = _repository.QueryableList<CategoryTranslation>()
            .Where(x => x.LanguageCode == request.input.Language)
                .OrderByDescending(e => e.CreatedAt)
            .Include(e => e.Category)
   
          
     

                //.Include(e => e.Category.Venue)
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return (list);
    }
}
