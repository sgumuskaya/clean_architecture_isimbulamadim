using Ardalis.Specification;
using Core.Entities;

namespace Core.Specifications.AccountSpecifications;

public class GetAssetByIdSpec : Specification<Asset>
{
    public GetAssetByIdSpec(Guid id)
    {
        Query.Where(e => e.Id == id);
        Query.Include(x => x.Book);
      
    }
}