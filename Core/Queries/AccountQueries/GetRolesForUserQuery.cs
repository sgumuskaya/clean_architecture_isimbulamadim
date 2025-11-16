using Core.Entities;
using MediatR;
using System.Data;

namespace Core.Queries.AcademicUserQueries
{
    public record GetRolesForUserQuery(string Email) : IRequest<List<Role>>;
}
