using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enums
{
    public enum OriginEnum
    {
        [Display(Name = "Türkçe")]
        Turkish = 1,
        [Display(Name = "Farsça")]
        Persian = 2,
        [Display(Name = "Arapça")]
        Arabic = 3,
        [Display(Name = "İbranice")]
        Hebrew = 4,
        [Display(Name = "Moğolca")]
        Mongolian = 5,
        [Display(Name = "Gürcüce")]
        Georgian = 6,
    }
}
