using Ardalis.Specification;
using Core.Entities;

namespace Core.Specifications.AccountSpecifications;

public class GetBookPageByIdSpec : Specification<BookPage>
{
    public GetBookPageByIdSpec(Guid id)
    {
        Query.Where(e => e.Id == id);
        Query.Include(x => x.Book);
    }
}