using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Artist : BaseEntity, IAggregateRoot
    {
        public ArtistTypeEnum ArtistType { get; set; }
        public List<ArtistTranslation> Translations { get; set; }
        public string Photo { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? CreatedBy { get; set; }
        public bool? Deleted { get; set; }
    }
}
