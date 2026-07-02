using IdentityCore.Models;

namespace Common.Models.Identity.Requests;

public class RegisterUserDTO
{
    public string Email { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string RepeatPassword { get; set; }
    public Role Role { get; set; }
}