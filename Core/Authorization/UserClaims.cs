using Core.Entities;
using System.Data;

namespace Core.Authorization;

public record UserClaims(string Email, UserRoles Role, List<Role> Roles);