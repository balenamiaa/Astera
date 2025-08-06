namespace Astera.Api.Extensions;

public static class AuthorizationBuilderExtensions
{
    public static RouteHandlerBuilder RequireScope(this RouteHandlerBuilder builder, params string[] scopes)
    {
        if (scopes == null || scopes.Length == 0)
            throw new ArgumentException("At least one scope must be specified.", nameof(scopes));

        builder.RequireAuthorization(policy => policy.RequireClaim("scope", scopes));
        return builder;
    }

    public static RouteHandlerBuilder RequireRole(this RouteHandlerBuilder builder, params string[] roles)
    {
        if (roles == null || roles.Length == 0)
            throw new ArgumentException("At least one role must be specified.", nameof(roles));

        builder.RequireAuthorization(policy => policy.RequireRole(roles));
        return builder;
    }
}
