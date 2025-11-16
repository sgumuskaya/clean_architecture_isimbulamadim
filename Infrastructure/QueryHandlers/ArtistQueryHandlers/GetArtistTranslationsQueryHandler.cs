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

namespace Infrastructure.QueryHandlers.ArtistTranslationQueryHandlers;
//public class GetArtistTranslationsQueryHandler : IRequestHandler<GetArtistTranslationsQuery, List<ArtistTranslation>>
//{
//    private readonly IRepository _repository;

//    public GetArtistTranslationsQueryHandler(IRepository repository) => _repository = repository;

//    public async Task<List<ArtistTranslation>> Handle(GetArtistTranslationsQuery request, CancellationToken cancellationToken)
//    {
//        //var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

//        //return user;


//        var list = _repository.QueryableList<ArtistTranslation>()
//            .Where(x=> x.LanguageCode==request.input.Language)
//                .OrderByDescending(e => e.CreatedAt)
//            .Include(e => e.Artist)
//            .Include(e=> e.Artist.Venue)
//            .Include(e=> e.Artist.Venue.County)
//            //.Include(e=> e.Ca)
//                //.Include(k => k.Keyword)
//                //.Include(k => k.Role)
//                // .Include(k => k.Module)
//                .ToList();

//        return (list);
//    }
//}

public class GetAllArtistTranslationQueryHandler : IRequestHandler<GetArtistTranslationsQuery, PagedResponse<ArtistTranslation>>
{
    private readonly IRepository _repository;
    private readonly IMediator Mediator;

    public GetAllArtistTranslationQueryHandler(IRepository repository, IMediator mediator)
    {
        _repository = repository;
        Mediator = mediator;
    }

    public async Task<PagedResponse<ArtistTranslation>> Handle(GetArtistTranslationsQuery request, CancellationToken cancellationToken)
    {



        var list = _repository.QueryableList<ArtistTranslation>()
            .Where(x => x.LanguageCode == request.input.Language)
                .OrderByDescending(e => e.CreatedAt)
            .Include(e => e.Artist)
            //.Include(e => e.Artist.Venue)
            //.Include(e => e.Artist.Venue.County)
                //.Include(e => e.Ca)
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return await _repository.PageAsync(request.Pagination, new GetArtistTranslationSpec());
    }
}