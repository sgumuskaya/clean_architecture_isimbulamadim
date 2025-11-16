using Ardalis.Specification;
using Core.Entities;

namespace Core.Specifications.AccountSpecifications;

public sealed class GetRefreshTokenByUserSpec : Specification<RefreshToken>
{
    public GetRefreshTokenByUserSpec(Guid id)
    {
        Query.Where(e => e.UserId == id);
    }
}
