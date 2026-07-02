using System;

namespace IdentityCore.Models;

public class Permission
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Description { get; private set; }

    public Permission(string name, string description)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
    }
}