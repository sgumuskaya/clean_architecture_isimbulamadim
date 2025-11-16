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

namespace Infrastructure.QueryHandlers.PostTranslationQueryHandlers;
public class GetAllPostTranslationQueryHandler : IRequestHandler<GetPostTranslationsQuery, PagedResponse<PostTranslation>>
{
    private readonly IRepository _repository;
    private readonly IMediator Mediator;

    public GetAllPostTranslationQueryHandler(IRepository repository, IMediator mediator)
    {
        _repository = repository;
        Mediator = mediator;
    }

    public async Task<PagedResponse<PostTranslation>> Handle(GetPostTranslationsQuery request, CancellationToken cancellationToken)
    {



        var list = _repository.QueryableList<PostTranslation>()
            .Where(x => x.LanguageCode == request.input.Language)
                .OrderByDescending(e => e.CreatedAt)
            .Include(e => e.Post)
                //.Include(e => e.Post.Post)
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return await _repository.PageAsync(request.Pagination, new GetPostTranslationSpec());
    }
}