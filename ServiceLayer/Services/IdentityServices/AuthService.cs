using Common.Models.Identity.Requests;
using Identity.Persistence;

namespace ServiceLayer.Services.IdentityServices;

public class AuthService (IdentityContext context) : IAuthService
{
    private readonly IdentityContext _context = context;

    public async Task<Guid> RegisterAsync(RegisterUserDTO userDTO, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userDTO);
        
        
    }
}