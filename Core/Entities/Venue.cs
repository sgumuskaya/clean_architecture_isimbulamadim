using Core.BaseEntities;
using Core.BaseInterfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities;
public class Venue : BaseEntity, IAggregateRoot
{
    //public string VenueName { get; set; }
    //public string VenueShortDesc { get; set; }
    //public string VenueDesc { get; set; }
    public string Lat { get; set; }
    public string Long { get; set; }
    public string MapUrl { get; set; }
    public Guid? CountyId { get; set; }
    [ForeignKey("CountyId")]
    public County County { get; set; }
    //public List<Event> Events { get; set; }
    public Guid? CreatedBy { get; set; }

    //public DateTime? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool? Deleted { get; set; }
}