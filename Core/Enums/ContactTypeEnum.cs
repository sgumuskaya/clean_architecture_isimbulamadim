using System.Text.Json.Serialization;

namespace Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ContactTypeEnum
{
    ContactForm = 1,
    NewQuestionForm = 2
}