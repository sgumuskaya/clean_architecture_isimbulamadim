using Core.Authorization;
using Core.Entities;
using MediatR;

namespace Core.Queries.AccountQueries;

public record TryGetAccountByEmailQuery(string Email, UserClaims User = null) : IRequest<User>;
public record GetAccountByEmailAndPasswordQuery(string Email, string Password) : IRequest<User>;
