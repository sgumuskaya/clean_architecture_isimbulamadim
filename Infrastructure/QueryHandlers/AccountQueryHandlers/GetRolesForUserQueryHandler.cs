using Core.BaseInterfaces;
using Core.Entities;
using Core.Queries.AcademicUserQueries;
using Core.Specifications.AccountSpecifications;
using MediatR;
using System.Data;

namespace Infrastructure.QueryHandlers.AcademicUserQueryHandlers
{
    public class GetRolesForUserQueryHandler : IRequestHandler<GetRolesForUserQuery, List<Role>>
    {
        private readonly IRepository _repository;

        public GetRolesForUserQueryHandler(IRepository repository) => _repository = repository;

        public async Task<List<Role>> Handle(GetRolesForUserQuery request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdAsync(new GetAccountByEmailSpec(request.Email));



            if (user != null)
            {
                return user.Roles;
            }

            return new List<Role>();
        }
    }
}
