using Ardalis.Specification;
using Core.Entities;

namespace Core.Specifications.AccountSpecifications;

public class GetBookByIdSpec : Specification<Book>
{
    public GetBookByIdSpec(Guid id)
    {
        Query.Where(e => e.Id == id);
        Query.Include(x => x.Pages.Where(y=> y.Status==StatusEnum.Active));
        Query.Include(x => x.Assets.Where(y => !y.Deleted));
    }
}