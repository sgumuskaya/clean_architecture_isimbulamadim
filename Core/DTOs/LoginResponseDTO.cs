using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class LoginResponseDTO
{
    [Required]
    public string Token { get; set; }
    [Required]
    public string RefreshToken { get; set; }
    [Required]
    public bool RequirePasswordChange { get; set; }
    public UserDTO User { get; set; }
}