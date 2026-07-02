using System;

namespace IdentityCore.Models;

public class RolePermission
{
    public Guid PermissionId { get; init; }
    public Permission Permission { get; private set; }
    public Guid RoleId { get; init; }
    public Role Role { get; private set; }
}