using System.Text.Json.Serialization;

namespace Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum VoteTypeEnum
{
    Like = 1,
    Dislike = 2
}