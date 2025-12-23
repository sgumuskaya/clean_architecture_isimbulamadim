using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Entities.Newsletter;
using Core.Enums;

namespace Core.Entities;

public class User : BaseEntity, IAggregateRoot
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string Name { get; set; }
    public string? Surname { get; set; }
    public string? Avatar {  get; set; }
    public bool isEmailVerified { get; set; }
    public string emailVerifyCode { get; set; }
    public DateTime? emailVerifySendDate { get; set; }
    public DateTime? emailVerifiedDate { get; set; }

    public string forgotPasswordEmailVerifyCode { get; set; }
    public DateTime? forgotPasswordEmailSendDate { get; set; }
    public DateTime? forgotPasswordChangeDate { get; set; }
    public DateTime? passwordChangeDate { get; set; }

    public bool IsExternal { get; set; }

    public bool SendNotifications { get; set; } = true;
    public bool RequirePasswordChange { get; set; } = false;

    public RefreshToken Token { get; set; }

    public ICollection<PushNotificationSubscription> PushNotificationSubscriptions { get; set; }
    public ICollection<PasswordAction> PasswordActions { get; set; }
    public ICollection<EmailRecipient> ReceivedNewsletterEmails { get; set; }

    public ICollection<NewsletterEmail> PublishedNewsletterEmails { get; set; }

    public List<Role> Roles { get; set; }
    public LanguageEnum Language {  get; set; }=LanguageEnum.EN;
    public County County { get; set; }
    public Guid? CountyId { get; set; }
    public bool EmailUpdatePermission { get; set; } = false;
}