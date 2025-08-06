using Astera.Shared.Models.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    public static WebApplicationBuilder AddAuthenticationConfig(this WebApplicationBuilder builder)
    {
        var options = builder.AddOptions<AuthOptions>(AuthOptions.SectionName);

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
                opts.Authority = options.AuthorityUrl;
                opts.Audience = options.Audience;
                var issuerWithoutSlash = options.AuthorityUrl.TrimEnd('/');
                opts.TokenValidationParameters.ValidIssuers =
                [
                    issuerWithoutSlash,
                    issuerWithoutSlash + "/"
                ];

                // Bcz the auth0 mock server uses a self-signed certificate. I guess on some platforms it gets rejected?
                // Let's accept any certificate in testing environment.
                if (builder.Environment.IsEnvironment("Testing"))
                {
                    opts.BackchannelHttpHandler = new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback =
                            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                    };
                }
            });

        return builder;
    }
}
