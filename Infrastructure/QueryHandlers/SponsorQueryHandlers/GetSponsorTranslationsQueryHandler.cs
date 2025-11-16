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

namespace Infrastructure.QueryHandlers.SponsorTranslationQueryHandlers;

public class GetAllSponsorTranslationQueryHandler : IRequestHandler<GetSponsorTranslationsQuery, PagedResponse<SponsorTranslation>>
{
    private readonly IRepository _repository;
    private readonly IMediator Mediator;

    public GetAllSponsorTranslationQueryHandler(IRepository repository, IMediator mediator)
    {
        _repository = repository;
        Mediator = mediator;
    }

    public async Task<PagedResponse<SponsorTranslation>> Handle(GetSponsorTranslationsQuery request, CancellationToken cancellationToken)
    {



        var list = _repository.QueryableList<SponsorTranslation>()
            .Where(x => x.LanguageCode == request.input.Language)
                .OrderByDescending(e => e.CreatedAt)
            .Include(e => e.Sponsor)
                //.Include(e => e.Sponsor.Sponsor)
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return await _repository.PageAsync(request.Pagination, new GetSponsorTranslationSpec());
    }
}