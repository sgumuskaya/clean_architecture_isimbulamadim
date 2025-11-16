using Core.BaseEntities;
using Core.Entities;
using Core.Enums;

namespace Core.DTOs;

public class NotificationDTO : ObjectConverter<NotificationDTO, Notification>
{
    public Guid Id { get; private set; }
    public Guid EntityId { get; private set; }
    public Guid RecipientId { get; private set; }
    public NotificationType Type { get; private set; }
    public string IssuerName { get; private set; }
    public string IssuerAction { get; private set; }
    public DateTime CreatedDate { get; private set; }

    public override NotificationDTO CopyFields(Notification obj)
    {
        Id = obj.Id;
        RecipientId = obj.RecipientUserId ?? Guid.Empty;
        Type = obj.Type;
        CreatedDate = obj.CreatedAt;

        switch (obj.Type)
        {
            default:
                break;
        }

        return this;
    }
}