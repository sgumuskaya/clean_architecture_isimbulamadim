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
using Core.BaseEntities;
using Core.Specifications;

namespace Infrastructure.QueryHandlers.EventTranslationQueryHandlers;
//public class GetEventTranslationsQueryHandler : IRequestHandler<GetEventTranslationsQuery, List<EventTranslation>>
//{
//    private readonly IRepository _repository;

//    public GetEventTranslationsQueryHandler(IRepository repository) => _repository = repository;

//    public async Task<List<EventTranslation>> Handle(GetEventTranslationsQuery request, CancellationToken cancellationToken)
//    {
//        //var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

//        //return user;
  

//        var list = _repository.QueryableList<EventTranslation>()
//            .Where(x=> x.LanguageCode==request.input.Language)
//                .OrderByDescending(e => e.CreatedAt)
//            .Include(e => e.Event)
//            .Include(e=> e.Event.Venue)
//            .Include(e=> e.Event.Venue.County)
//            //.Include(e=> e.Ca)
//                //.Include(k => k.Keyword)
//                //.Include(k => k.Role)
//                // .Include(k => k.Module)
//                .ToList();

//        return (list);
//    }
//}

public class GetAllEventTranslationQueryHandler : IRequestHandler<GetEventTranslationsQuery, PagedResponse<EventTranslation>>
{
    private readonly IRepository _repository;
    private readonly IMediator Mediator;

    public GetAllEventTranslationQueryHandler(IRepository repository, IMediator mediator)
    {
        _repository = repository;
        Mediator = mediator;
    }

    public async Task<PagedResponse<EventTranslation>> Handle(GetEventTranslationsQuery request, CancellationToken cancellationToken)
    {
 


        var list = _repository.QueryableList<EventTranslation>()
            .Where(x => x.LanguageCode == request.input.Language)
                .OrderByDescending(e => e.CreatedAt)
            .Include(e => e.Event)
            .Include(e => e.Event.Venue)
            .Include(e => e.Event.Venue.County)
            //.Include(e => e.Ca)
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return await _repository.PageAsync(request.Pagination, new GetEventTranslationSpec());
    }
}