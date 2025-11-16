namespace Infrastructure.QueryHandlers.AccountQueryHandlers;

using Core.BaseInterfaces;
using Core.Entities;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.Specifications.AccountSpecifications;
using MediatR;

public class GetAccountByEmailQueryHandler : IRequestHandler<TryGetAccountByEmailQuery, User>
{
    private readonly IRepository _repository;

    public GetAccountByEmailQueryHandler(IRepository repository) => _repository = repository;

    public async Task<User> Handle(TryGetAccountByEmailQuery request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

        return user;
    }
}