using Ardalis.Specification;
using Core.Entities;

namespace Core.Specifications.AccountSpecifications;

public sealed class GetRefreshTokenSpec : Specification<RefreshToken>
{
    public GetRefreshTokenSpec(string refreshToken)
    {
        Query.Where(e => e.Token == refreshToken)
            .Include(e => e.User);
    }
}
