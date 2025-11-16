using Ardalis.Specification;
using Core.Entities;

namespace Core.Specifications.AccountSpecifications;

public class GetAccountByEmailSpec : Specification<User>
{
    public GetAccountByEmailSpec(string email)
    {
        Query.Include(x => x.County).ThenInclude(y=> y.Translations);
        Query.Where(e => e.Email == email);
    }
}