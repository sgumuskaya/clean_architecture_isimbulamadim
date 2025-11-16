using System.Text.Json.Serialization;

namespace Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BookTypeEnum
{
    Template = 1,
    UserBook = 2
}