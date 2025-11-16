using Core.BaseEntities;
using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class GetVenueTranslationsDTO : ObjectConverter<GetVenueTranslationsDTO, VenueTranslation>
    {
        public LanguageEnum Language { get; set; }

        public override GetVenueTranslationsDTO CopyFields(VenueTranslation obj)
        {
            Language = obj.LanguageCode;
            //Id = obj.Id;
            //RecipientId = obj.RecipientUserId ?? Guid.Empty;
            //Type = obj.Type;
            //CreatedDate = obj.CreatedAt;

            //switch (obj.Type)
            //{
            //    default:
            //        break;
            //}

            return this;
        }
    }
}
