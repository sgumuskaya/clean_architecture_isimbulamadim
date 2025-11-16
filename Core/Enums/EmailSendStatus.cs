using System.Text.Json.Serialization;

namespace Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EmailSendStatus
{
    Pending,
    Sent,
    Error
}