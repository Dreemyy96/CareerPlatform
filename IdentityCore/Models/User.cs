using System;

namespace IdentityCore.Models;

public class User
{
    public Guid Id { get; init; }
    public string Email { get; private set; }
    public string UserName { get; private set; }
    public string PasswordHash { get; private set; }
    public Role Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; init; }

    public User(string email, string userName, string passwordHash, Role role)
    {
        Id = Guid.NewGuid();
        Email = email;
        UserName = userName;
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
        CreatedAt = DateTimeOffset.Now;
    }
    
    public void Deactivate()
    {
        IsActive = false;
    }
}