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

namespace Infrastructure.QueryHandlers.CountyTranslationQueryHandlers;
public class GetCountyTranslationsQueryHandler : IRequestHandler<GetCountyTranslationsQuery, List<CountyTranslation>>
{
    private readonly IRepository _repository;

    public GetCountyTranslationsQueryHandler(IRepository repository) => _repository = repository;

    public async Task<List<CountyTranslation>> Handle(GetCountyTranslationsQuery request, CancellationToken cancellationToken)
    {
        //var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

        //return user;


        var list = _repository.QueryableList<CountyTranslation>()
            .Where(x => x.LanguageCode == request.input.Language)
                .OrderBy(e => e.CountyName)
            .Include(e => e.County)
            //.Include(e => e.County.Venue)
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return (list);
    }
}
