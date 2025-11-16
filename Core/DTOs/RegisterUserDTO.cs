using Core.Entities;
using Core.Enums;

namespace Core.DTOs;

public class RegisterUserDTO
{
    public string Name { get; set; }
    public string Surname { get; set; }
    //public string Phone { get; set; }
    public Role Role { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string Password2 { get; set; }
    public LanguageEnum Language { get; set; }
    public Guid CountyId { get; set; }
    public bool EmailUpdatePermission { get; set; }
}