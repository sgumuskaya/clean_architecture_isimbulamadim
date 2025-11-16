namespace Infrastructure.QueryHandlers.AccountQueryHandlers;

using Core.BaseInterfaces;
using Core.Entities;
using Core.Errors;
using Core.Queries;
using Core.Queries.AccountQueries;
using Core.Specifications.AccountSpecifications;
using MediatR;

public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, Book>
{
    private readonly IRepository _repository;

    public GetBookByIdQueryHandler(IRepository repository) => _repository = repository;

    public async Task<Book> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(new GetBookByIdSpec(request.Id));

        return user;
    }
}