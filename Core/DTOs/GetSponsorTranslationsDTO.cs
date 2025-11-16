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
    public class GetSponsorTranslationsDTO : ObjectConverter<GetSponsorTranslationsDTO, SponsorTranslation>
    {
        public LanguageEnum Language { get; set; }

        public override GetSponsorTranslationsDTO CopyFields(SponsorTranslation obj)
        {
            Language = obj.LanguageCode;
            
            return this;
        }
    }
}
