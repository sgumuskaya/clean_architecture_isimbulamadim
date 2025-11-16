using System.Text.Json.Serialization;

namespace Core.Enums.Newsletter;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EmailPriority
{
    Low,
    Normal,
    High
}