using System.Text.Json.Serialization;

namespace Core.Entities;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Role
{
    Admin,
    User,
    Teacher,
    Student,
    Personal,
    SchoolPrincipal
    //Dean,
    //ViceDean,
    //FacultyAdmin,
    //InternshipAdmin,
    //Professor,
    //Student,
    //All,
    //Rector,
    //GeneralDirector,
    //EconomicDirector,
    //LegalCounselor,
    //PreventiveFinancialControl,
    //UniversityAccordResponsible,
    //Company,
    //DepartmentDirector,
    //StudyProgramCoordinator,
    //AdministrativeAccordsResponsible,
    //DepartmentSecretary,
    //NewsletterAdmin,
    //FacultyContactsResponsible,
    //FeedbackAdmin
}