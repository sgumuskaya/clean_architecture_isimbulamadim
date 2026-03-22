using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Core.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum GenderEnum
    {
        [Display(Name = "Erkek")]
        Male=1,
        [Display(Name = "Kız")]
        Female=2, 
        [Display(Name = "Unisex")]
        Unisex = 3,
    }
}
