using Core.DTOs;
using MediatR;

namespace Core.Commands.RefreshTokenCommands;

public record SaveRefreshTokenCommand(AddRefreshTokenDTO TokenDTO) : IRequest;
