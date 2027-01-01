using System.Security.Claims;

namespace Shared.Extensions;

public static class UserExtenstions
{
public static string? GetUserId(this ClaimsPrincipal user) =>
    user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
}
