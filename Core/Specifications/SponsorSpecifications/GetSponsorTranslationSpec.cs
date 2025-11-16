using Ardalis.Specification;
using Core.Authorization;
using Core.Entities;

namespace Core.Specifications
{
    public class GetSponsorTranslationSpec : Specification<SponsorTranslation>
    {
        public GetSponsorTranslationSpec()
        {
            //Query.Where(e => e.RecipientUserId == recipientId);

            Query.OrderByDescending(e => e.CreatedAt);
        }
    }
}
