using System.Security.Claims;
using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Domain.Common;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ImpressionsEcole.Api.Services;

internal sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public bool EstConnecte => User?.Identity?.IsAuthenticated == true;

    public Guid Id => Guid.TryParse(User?.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id)
        ? id : throw new UnauthorizedAccessException();

    public Role Role => Enum.TryParse<Role>(User?.FindFirstValue(ClaimTypes.Role), out var r)
        ? r : throw new UnauthorizedAccessException();
}
