using System.Text.Json.Serialization;

namespace Core.Authorization;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRoles
{
    User,
    Company,
    Admin
}