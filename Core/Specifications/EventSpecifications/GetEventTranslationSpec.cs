using Ardalis.Specification;
using Core.Authorization;
using Core.Entities;

namespace Core.Specifications
{
    public class GetEventTranslationSpec : Specification<EventTranslation>
    {
        public GetEventTranslationSpec()
        {
            //Query.Where(e => e.RecipientUserId == recipientId);

            Query.OrderByDescending(e => e.CreatedAt);
        }
    }
}
