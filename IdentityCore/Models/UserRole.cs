using System;

namespace IdentityCore.Models;

public class UserRole
{
    public Guid UserId { get; init; }
    public User User { get; private set; }
    public Guid RoleId { get; init; }
    public Role Role { get; private set; }
}