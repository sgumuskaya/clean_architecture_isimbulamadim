using Core.BaseInterfaces;
using Core.Entities;
using Core.Errors;
using Core.Queries.AccountQueries;
using Core.Specifications.AccountSpecifications;
using MediatR;

namespace Infrastructure.QueryHandlers.AccountQueryHandlers;

public class GetAccountByEmailAndPasswordQueryHandler : IRequestHandler<GetAccountByEmailAndPasswordQuery, User>
{
    private readonly IRepository _repository;

    public GetAccountByEmailAndPasswordQueryHandler(IRepository repository) => _repository = repository;

    public async Task<User> Handle(GetAccountByEmailAndPasswordQuery request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));

        if (user == null)
        {
            throw new NotFoundException($"Company user with email {request.Email} was not found!");
        }

        if (user.Password != request.Password)
        {
            throw new BadRequestException($"Company user with email {request.Email} has no password with hash {request.Password}!");
        }

        return user;
    }
}