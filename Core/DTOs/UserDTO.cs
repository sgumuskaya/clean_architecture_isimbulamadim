using Core.BaseEntities;
using Core.Entities;
using Core.Enums;

namespace Core.DTOs;

public class UserDTO : ObjectConverter<UserDTO, User>
{
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string AcademicTitle { get; set; }
    public string Description { get; set; }
    public string Nationality { get; set; }
    public DateTime DateOfBirth { get; set; }
  
    public string AreaOfInterest { get; set; }
    public List<string> Keywords { get; set; }
    public string CvLink { get; set; }
    public string Avatar { get; set; }

    public string Email { get; set; }
    public string Phone { get; set; }
    public List<Role> Roles { get; set; }
    public LanguageEnum Language { get; set; }
    public County County { get; set; }
    public bool EmailUpdatePermission { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string emailVerifyCode { get; set; }
    public DateTime? emailVerifySendDate { get; set; }
    public DateTime? emailVerifiedDate { get; set; }
    public bool isEmailVerified { get; set; }

    public string forgotPasswordEmailVerifyCode { get; set; }
    public DateTime? forgotPasswordEmailSendDate { get; set; }
    public override UserDTO CopyFields(User obj)
    {
        UserId = obj.Id;
        Name = obj.Name;
        Surname = obj.Surname;
        Avatar = obj.Avatar;
        Roles = obj.Roles;
        Email = obj.Email;
        Language=obj.Language;
        County = obj.County;
        EmailUpdatePermission = obj.EmailUpdatePermission;
        CreatedAt = obj.CreatedAt;
        emailVerifyCode=obj.emailVerifyCode;
        emailVerifySendDate = obj.emailVerifySendDate;
        emailVerifiedDate = obj.emailVerifiedDate;
        isEmailVerified = obj.isEmailVerified;
        forgotPasswordEmailVerifyCode = obj.forgotPasswordEmailVerifyCode;
        forgotPasswordEmailSendDate = obj.forgotPasswordEmailSendDate;

        return this;
    }
}