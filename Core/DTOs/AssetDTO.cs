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
    public class AssetDTO : ObjectConverter<AssetDTO, Asset>
    {
        public Guid Id { get; set; }
        public string AssetTitle { get; set; }
        public Guid BookId { get; set; }
        public Book Book { get; set; }
        public string AssetGuid { get; set; }
        public Guid CategoryId { get; set; }
        public Guid ClassRoomId { get; set; }
        public bool Deleted { get; set; }
        public override AssetDTO CopyFields(Asset obj)
        {
            Id = obj.Id;
            AssetTitle = obj.AssetTitle;
            BookId = obj.BookId;
            AssetGuid = obj.AssetGuid;
            CategoryId = obj.CategoryId;
            ClassRoomId = obj.ClassRoomId;
            Deleted = obj.Deleted;
            return this;
        }
    }
}
