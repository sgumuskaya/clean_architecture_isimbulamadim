using System.Text.Json.Serialization;

namespace Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BookVersionTypeEnum
{
    GalleryVersion=1,
    StandardVersion=2
}