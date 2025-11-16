using Core.BaseEntities;
using Core.BaseInterfaces;

namespace Core.Entities;

public class PushNotificationSubscription : BaseEntity, IAggregateRoot
{
    public string Endpoint { get; set; }
    public DateTime ExpirationTime { get; set; }
    public string P256dh { get; set; }
    public string Auth { get; set; }
    public Guid? AcademicUserId { get; set; }
    public Guid? CompanyUserId { get; set; }

    public User CompanyUser { get; set; }
}