using System.Text.Json.Serialization;

namespace Core.Entities;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StatusEnum
{
    Active=1,
    Draft=2,
    WaitingApproval=3,
    Deleted=4
}