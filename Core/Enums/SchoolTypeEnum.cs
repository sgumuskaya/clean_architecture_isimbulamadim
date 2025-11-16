using System.Text.Json.Serialization;

namespace Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SchoolTypeEnum
{
    PrivateSchool = 1,
    PublicSchool = 2
}
