using Core.BaseEntities;
using Core.BaseInterfaces;

namespace Core.Entities;

public class PasswordAction : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; set; }
    public bool IsComplete { get; set; }

    public User CompanyUser { get; set; }
}