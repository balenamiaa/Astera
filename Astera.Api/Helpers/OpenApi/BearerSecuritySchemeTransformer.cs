using Astera.Shared;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace Astera.Api.Helpers.OpenApi;

public sealed class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider) : IOpenApiDocumentTransformer
{
    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        var authenticationSchemes = await authenticationSchemeProvider.GetAllSchemesAsync();
        if (authenticationSchemes.Any(authScheme => authScheme.Name == JwtBearerDefaults.AuthenticationScheme))
        {
            const string bearerId = JwtBearerDefaults.AuthenticationScheme;
            const string cookieId = GlobalConstants.SessionIdCookieName;

            document.Components ??= new OpenApiComponents();

            // Bearer token (Authorization header)
            document.Components.SecuritySchemes.Add(bearerId, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                In = ParameterLocation.Header,
                BearerFormat = "JWT",
                Description = "Standard OAuth 2.0 Bearer token sent in the Authorization header."
            });

            // BFF session cookie – extracted server-side by middleware
            document.Components.SecuritySchemes.Add(cookieId, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Cookie,
                Name = GlobalConstants.SessionIdCookieName,
                Description = $"Session cookie set after successful login (\"{GlobalConstants.SessionIdCookieName}\")."
            });

        }
    }
}
