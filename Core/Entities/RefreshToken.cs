using Core.BaseEntities;
using Core.BaseInterfaces;

namespace Core.Entities;

public class RefreshToken : BaseEntity, IAggregateRoot
{
    public string Email { get; set; }
    public string Token { get; set; }
    public Guid UserId { get; set; }
    public DateTime ExpirationDate { get; set; }
    public User User { get; set; }
}