using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class AddArtistDTO
    {
        public Guid? ArtistId { get; set; }
        public LanguageEnum LanguageCode { get; set; }
        public string Name { get; set; }
        public ArtistTypeEnum ArtistType { get; set; }
        public string Photo { get; set; }
    }
}
