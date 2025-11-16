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
using Core.Specifications;

namespace Infrastructure.QueryHandlers.EventSponsorQueryHandlers;
public class GetEventSponsorsQueryHandler : IRequestHandler<GetEventSponsorsQuery, List<EventSponsor>>
{
    private readonly IRepository _repository;

    public GetEventSponsorsQueryHandler(IRepository repository) => _repository = repository;

    public async Task<List<EventSponsor>> Handle(GetEventSponsorsQuery request, CancellationToken cancellationToken)
    {
        //var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

        //return user;


        //var list = _repository.QueryableList<EventSponsor>()
        //        .OrderByDescending(e => e.CreatedAt)
        //        .Include(a => a.Event)
        //    .Include(e => e.Sponsor)
          
        //        .ToList();
        return _repository.QueryableList( new GetEventSponsorSpec(request.input.Language)).ToList();

        //return (list);
    }
}
