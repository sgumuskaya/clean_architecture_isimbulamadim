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

namespace Infrastructure.QueryHandlers.EventQueryHandlers;
public class GetEventsQueryHandler : IRequestHandler<GetEventsQuery, List<Event>>
{
    private readonly IRepository _repository;

    public GetEventsQueryHandler(IRepository repository) => _repository = repository;

    public async Task<List<Event>> Handle(GetEventsQuery request, CancellationToken cancellationToken)
    {
        //var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

        //return user;
    

        var list = _repository.QueryableList<Event>()
                .OrderByDescending(e => e.CreatedAt)
                .Include(a => a.Translations)
            //.Where(x => x.Translations.Any(y => y.LanguageCode == request.input.LanguageCode))
            .Include(e => e.Venue)
             .Include(e => e.Category)
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return (list);
    }
}
