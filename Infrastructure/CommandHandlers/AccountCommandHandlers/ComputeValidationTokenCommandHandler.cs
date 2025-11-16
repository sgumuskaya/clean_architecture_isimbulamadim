using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Core.Commands.AccountCommands;
using Infrastructure.Options;
using MediatR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.CommandHandlers.AccountCommandHandlers;

public class ComputeValidationTokenCommandHandler : IRequestHandler<ComputeValidationTokenCommand, string>
{
    private readonly JwtConfiguration _jwtConfiguration;

    public ComputeValidationTokenCommandHandler(IOptions<JwtConfiguration> jwtConfiguration) =>
        _jwtConfiguration = jwtConfiguration.Value;
    public Task<string> Handle(ComputeValidationTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtConfiguration.Key);
        key = key.Length >= 32 ? key : key.Concat(new byte[32 - key.Length]).ToArray();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new(new[] { new Claim(ClaimTypes.NameIdentifier, request.Email) }),
            Claims = new Dictionary<string, object>()
            {
                { "email", request.Email },
            },
            IssuedAt = request.IssuedAt,
            Expires = request.IssuedAt.Add(request.ExpiresIn),
            NotBefore = request.NotBefore,
            Issuer = _jwtConfiguration.Issuer,
            Audience = _jwtConfiguration.Audience,
            SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return Task.FromResult(tokenHandler.WriteToken(token));
    }
}