using System;

namespace IdentityCore.Models;

public class Role
{
    public Guid Id { get; init; }
    public string Name { get; init; }

    public Role(string roleName)
    {
        Id = Guid.NewGuid();
        Name = roleName;
    }
}