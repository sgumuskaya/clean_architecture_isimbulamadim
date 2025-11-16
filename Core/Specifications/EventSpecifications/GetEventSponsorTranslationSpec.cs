using Ardalis.Specification;
using Core.Authorization;
using Core.Entities;
using Core.Enums;

namespace Core.Specifications
{
    public class GetEventSponsorSpec : Specification<EventSponsor>
    {
        public GetEventSponsorSpec(LanguageEnum LanguageCode)
        {
            //Query.Where(e => e.RecipientUserId == recipientId);

            Query.OrderByDescending(e => e.CreatedAt);
            //Query.Include(a => a.Event);
            //Query.Include(a => a.Event.Translations.Where(z => z.LanguageCode == LanguageCode));
            Query.Include(e => e.Sponsor);
            Query.Include(a => a.Sponsor.Translations.Where(z => z.LanguageCode == LanguageCode));
        }
    }
}
