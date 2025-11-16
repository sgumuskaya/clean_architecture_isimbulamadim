using System.Text.Json.Serialization;

namespace Core.Entities;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EmailSendStrategy
{
    RoleBased,
    MultiUser
}