using Core.BaseInterfaces;
using Core.Commands.RefreshTokenCommands;
using Core.Entities;
using Core.Queries.AccountQueries;
using Core.Specifications.AccountSpecifications;
using MediatR;

namespace Infrastructure.CommandHandlers.AccountCommandHandlers;

public class SaveRefreshTokenCommandHandlers : IRequestHandler<SaveRefreshTokenCommand>
{
    private readonly IRepository _repository;
    private readonly IMediator Mediator;

    public SaveRefreshTokenCommandHandlers(IRepository repository, IMediator mediator)
    {
        _repository = repository;
        Mediator = mediator;
    }

    public async Task Handle(SaveRefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var account = await Mediator.Send(new TryGetAccountByEmailQuery(request.TokenDTO.Email), cancellationToken);
        var refreshTokenEntity = await _repository.GetByIdAsync(new GetRefreshTokenByUserSpec(account.Id));
        if (refreshTokenEntity != null)
        {
            refreshTokenEntity.Token = request.TokenDTO.Token;
            refreshTokenEntity.ExpirationDate = request.TokenDTO.ExpirationDate;

            await _repository.UpdateAsync(refreshTokenEntity);
        }
        else
        {
            var newRefreshTokenEntity = new RefreshToken
            {
                UserId = account.Id,
                ExpirationDate = request.TokenDTO.ExpirationDate,
                Token = request.TokenDTO.Token,
                Email = request.TokenDTO.Email
            };

            await _repository.AddAsync(newRefreshTokenEntity);
        }
    }
}