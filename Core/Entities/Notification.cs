using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;

namespace Core.Entities;

public class Notification : BaseEntity, IAggregateRoot
{
    public Guid? UserId { get; set; }
    public Guid? RecipientUserId { get; set; }
    public NotificationType Type { get; set; }

    public User User { get; set; }
    public User RecipientUser { get; set; }

}