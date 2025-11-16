using Core.BaseInterfaces;
using Core.Commands.AccountCommands;
using Core.Errors;
using Core.Specifications.AccountSpecifications;
using Infrastructure.Options;
using MediatR;
using Microsoft.Extensions.Options;

namespace Infrastructure.CommandHandlers.AccountCommandHandlers;

public class ComputeNewAccessTokenCommandHandler : IRequestHandler<ComputeNewAccessTokenCommand, string>
{
    private readonly IRepository _repository;
    private readonly IMediator Mediator;
    private readonly JwtConfiguration _jwtConfiguration;

    public ComputeNewAccessTokenCommandHandler(IOptions<JwtConfiguration> jwtConfiguration, IRepository repository, IMediator mediator)
    {
        _jwtConfiguration = jwtConfiguration.Value;
        _repository = repository;
        Mediator = mediator;
    }

    public async Task<string> Handle(ComputeNewAccessTokenCommand request, CancellationToken cancellationToken)
    {
        var refreshTokenEntity = await _repository.GetByIdAsync(new GetRefreshTokenSpec(request.RefreshToken));
        if (refreshTokenEntity == null)
        {
            throw new NotFoundException($"Refresh token not found!");
        }

        var now = DateTime.UtcNow;
        if (refreshTokenEntity.ExpirationDate.ToUniversalTime() < now)
        {
            throw new ForbiddenException($"The refresh token is expired!");
        }

        var newToken = await Mediator.Send(new ComputeValidationTokenCommand(refreshTokenEntity.Email, DateTime.UtcNow,
            TimeSpan.FromMinutes(30)), cancellationToken);
        return newToken;
    }
}