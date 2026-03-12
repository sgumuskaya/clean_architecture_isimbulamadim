using Ardalis.Specification;
using Core.Entities;

namespace Core.Specifications.AccountSpecifications;

public class GetCategoryByIdSpec : Specification<Category>
{
    public GetCategoryByIdSpec(Guid id)
    {
        Query.Where(e => e.Id == id);
        Query.Include(x => x.Translations);

    }
}