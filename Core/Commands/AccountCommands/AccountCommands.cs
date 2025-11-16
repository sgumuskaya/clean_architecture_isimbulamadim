using MediatR;

namespace Core.Commands.AccountCommands;

public record ComputeValidationTokenCommand(
    string Email,
    DateTime IssuedAt,
    TimeSpan ExpiresIn,
    DateTime? NotBefore = null) : IRequest<string>;

public record ComputeNewAccessTokenCommand(string RefreshToken) : IRequest<string>;

public record ComputeRefreshTokenCommand(
    string Email,
    DateTime IssuedAt,
    TimeSpan ExpiresIn,
    DateTime? NotBefore = null) : IRequest<string>;
