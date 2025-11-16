using Ardalis.Specification;
using Core.Authorization;
using Core.Entities;

namespace Core.Specifications
{
    public class GetVenueTranslationSpec : Specification<VenueTranslation>
    {
        public GetVenueTranslationSpec()
        {
            //Query.Where(e => e.RecipientUserId == recipientId);

            Query.OrderByDescending(e => e.CreatedAt);
        }
    }
}
