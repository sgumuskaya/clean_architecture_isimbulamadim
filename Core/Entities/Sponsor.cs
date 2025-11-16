using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities;
public class Sponsor : BaseEntity, IAggregateRoot
{
    public SponsorTypeEnum SponsorType { get; set; }
    public Guid? CountyId { get; set; }
    [ForeignKey("CountyId")]
    public County County { get; set; }
    public List<SponsorTranslation> Translations { get; set; }
    //public List<Event> Events { get; set; }
    public Guid? CreatedBy { get; set; }

    //public DateTime? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool? Deleted { get; set; }
}