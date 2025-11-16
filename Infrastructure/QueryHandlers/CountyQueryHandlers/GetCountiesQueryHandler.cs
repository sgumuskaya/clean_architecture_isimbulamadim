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

namespace Infrastructure.QueryHandlers.CountyQueryHandlers;
public class GetCountiesQueryHandler : IRequestHandler<GetCountiesQuery, List<County>>
{
    private readonly IRepository _repository;

    public GetCountiesQueryHandler(IRepository repository) => _repository = repository;

    public async Task<List<County>> Handle(GetCountiesQuery request, CancellationToken cancellationToken)
    {
        //var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

        //return user;


        var list = _repository.QueryableList<County>()
                .OrderByDescending(e => e.CreatedAt)
                //.Include(k => k.Keyword)
                //.Include(k => k.Role)
                // .Include(k => k.Module)
                .ToList();

        return (list);
    }
}
