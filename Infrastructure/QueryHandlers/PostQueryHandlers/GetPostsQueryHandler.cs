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

namespace Infrastructure.QueryHandlers.PostQueryHandlers;
public class GetPostsQueryHandler : IRequestHandler<GetPostsQuery, List<Post>>
{
    private readonly IRepository _repository;

    public GetPostsQueryHandler(IRepository repository) => _repository = repository;

    public async Task<List<Post>> Handle(GetPostsQuery request, CancellationToken cancellationToken)
    {
        //var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

        //return user;


        var list = _repository.QueryableList<Post>()
                .OrderByDescending(e => e.CreatedAt)
                .Include(e => e.Translations.Where(x=> x.LanguageCode==request.language))
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return (list);
    }
}
