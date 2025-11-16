using Ardalis.Specification;
using Core.Authorization;
using Core.Entities;

namespace Core.Specifications
{
    public class GetArtistTranslationSpec : Specification<ArtistTranslation>
    {
        public GetArtistTranslationSpec()
        {
            //Query.Where(e => e.RecipientUserId == recipientId);

            Query.OrderByDescending(e => e.CreatedAt);
        }
    }
}
