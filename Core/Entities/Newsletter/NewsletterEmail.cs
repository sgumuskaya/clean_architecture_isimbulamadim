using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;
using Core.Enums.Newsletter;
using System.Net.Mail;

namespace Core.Entities.Newsletter;

public class NewsletterEmail : BaseEntity, IAggregateRoot
{
    public Guid PublisherId { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public string NewsletterChannel { get; set; }
    public EmailPriority Priority { get; set; }
    public int InitialRecipientsCount { get; set; }
    public bool ExpeditionEnabled { get; set; }

    public User Publisher { get; set; }
    public ICollection<EmailRecipient> Recipients { get; set; }
}