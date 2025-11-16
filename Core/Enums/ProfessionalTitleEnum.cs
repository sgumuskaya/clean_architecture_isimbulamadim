using System.Text.Json.Serialization;

namespace Core.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ProfessionalTitleEnum
{
    NotApplicable = 0,
    TeachingAssistant = 1,
    Lecturer = 2,
    AssociatedProfessor = 3,
    Professor = 4
}
