using Core.BaseEntities;
using Core.Entities;

namespace Core.DTOs;

public class AddRefreshTokenDTO : ObjectConverter<AddRefreshTokenDTO, RefreshToken>
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string Token { get; set; }
    public DateTime ExpirationDate { get; set; }


    public override AddRefreshTokenDTO CopyFields(RefreshToken obj)
    {
        Id = obj.Id;
        Email = obj.Email;
        Token = obj.Token;
        ExpirationDate = obj.ExpirationDate;

        return this;
    }

}