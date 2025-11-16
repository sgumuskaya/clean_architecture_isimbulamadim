using System.Text.Json.Serialization;

namespace Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CompanyStateEnum
{
    Unverified,
    PendingAdminVerification,
    AdminApproved,
    AdminRejected,
    Active,
    Suspended
}