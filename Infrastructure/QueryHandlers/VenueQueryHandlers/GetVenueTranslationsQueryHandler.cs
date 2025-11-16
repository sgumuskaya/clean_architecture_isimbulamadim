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

namespace Infrastructure.QueryHandlers.VenueTranslationQueryHandlers;
//public class GetVenueTranslationsQueryHandler : IRequestHandler<GetVenueTranslationsQuery, List<VenueTranslation>>
//{
//    private readonly IRepository _repository;

//    public GetVenueTranslationsQueryHandler(IRepository repository) => _repository = repository;

//    public async Task<List<VenueTranslation>> Handle(GetVenueTranslationsQuery request, CancellationToken cancellationToken)
//    {
//        //var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

//        //return user;


//        var list = _repository.QueryableList<VenueTranslation>()
//            .Where(x => x.LanguageCode == request.input.Language)
//                .OrderByDescending(e => e.CreatedAt)
//            .Include(e => e.Venue)
//                //.Include(e => e.Venue.Venue)
//                //.Include(k => k.Keyword)
//                //.Include(k => k.Role)
//                // .Include(k => k.Module)
//                .ToList();

//        return (list);
//    }
//}
public class GetAllVenueTranslationQueryHandler : IRequestHandler<GetVenueTranslationsQuery, PagedResponse<VenueTranslation>>
{
    private readonly IRepository _repository;
    private readonly IMediator Mediator;

    public GetAllVenueTranslationQueryHandler(IRepository repository, IMediator mediator)
    {
        _repository = repository;
        Mediator = mediator;
    }

    public async Task<PagedResponse<VenueTranslation>> Handle(GetVenueTranslationsQuery request, CancellationToken cancellationToken)
    {



        var list = _repository.QueryableList<VenueTranslation>()
            .Where(x => x.LanguageCode == request.input.Language)
                .OrderByDescending(e => e.CreatedAt)
            .Include(e => e.Venue)
                //.Include(e => e.Venue.Venue)
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return await _repository.PageAsync(request.Pagination, new GetVenueTranslationSpec());
    }
}