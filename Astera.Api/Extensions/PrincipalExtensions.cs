using System.Security.Claims;
using System.Security.Principal;

namespace Astera.Api.Extensions;

public static class PrincipalExtensions
{
    public static string GetSubjectId(this IPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal.Identity);
        return principal.Identity.GetSubjectId();
    }

    public static string GetSubjectId(this IIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(identity);

        var id = identity as ClaimsIdentity;

        // Try the mapped NameIdentifier claim first
        var claim = id!.FindFirst(ClaimTypes.NameIdentifier);

        // Fallback to the raw "sub" claim if mapping is disabled
        claim ??= id.FindFirst("sub");

        if (claim == null)
            throw new InvalidOperationException("Subject identifier claim is missing");

        return claim.Value;
    }

    public static string? TryGetSubjectId(this IIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(identity);

        var id = identity as ClaimsIdentity;
        var claim = id!.FindFirst(ClaimTypes.NameIdentifier) ?? id.FindFirst("sub");

        return claim?.Value;
    }

    public static bool IsAuthenticated(this IPrincipal principal)
    {
        return principal is { Identity.IsAuthenticated: true };
    }
}
