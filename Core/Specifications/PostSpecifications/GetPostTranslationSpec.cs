using Ardalis.Specification;
using Core.Authorization;
using Core.Entities;

namespace Core.Specifications
{
    public class GetPostTranslationSpec : Specification<PostTranslation>
    {
        public GetPostTranslationSpec()
        {
            //Query.Where(e => e.RecipientUserId == recipientId);

            Query.OrderByDescending(e => e.CreatedAt);
        }
    }
}
