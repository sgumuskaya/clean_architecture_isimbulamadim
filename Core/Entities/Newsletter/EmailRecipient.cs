using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;

namespace Core.Entities.Newsletter;

public class EmailRecipient : BaseEntity, IAggregateRoot
{
    public Guid EmailId { get; set; }
    public Guid? UserRecipientId { get; set; }
    public Guid RecipientId => UserRecipientId ?? Guid.Empty;
    public EmailSendStatus Status;

    public virtual User UserRecipient { get; set; }
    public virtual NewsletterEmail Email { get; set; }
}