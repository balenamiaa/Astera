using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Astera.Api.Data;
using Astera.Tests.Integration.Fakers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using WireMock;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Types;

namespace Astera.Tests.Integration;

public sealed class ApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _connectionString =
        $"Host=localhost:5432;Username=postgres;Password=postgres;Database=astera_tests_{Guid.NewGuid():N}";

    private bool _initialized = false;

    public static readonly WireMockServer Auth0Mock = WireMockServer.Start(port: 34229, useSSL: true);
    public static readonly RSA PrivateKey = RSA.Create(2048);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Ensure the test environment uses HTTPS for secure cookies
        builder.UseUrls("https://localhost");

        builder
            .UseEnvironment("Testing")
            .ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection([
                    new KeyValuePair<string, string?>("Database:ConnectionString", _connectionString),
                    new KeyValuePair<string, string?>("Auth0:AuthorityUrl", Auth0Mock.Url),
                    new KeyValuePair<string, string?>("Auth0:Audience", "dummy-audience"),
                    new KeyValuePair<string, string?>("Auth0:ClientId", "dummy-client-id"),
                    new KeyValuePair<string, string?>("Auth0:ClientSecret", "dummy-client-secret")
                ]);
            });

        // Set up Auth0 mock endpoints once
        MockAuthZeroEndpoints();
    }

    private static string GenerateCertificate()
    {
        var certificate = new CertificateRequest("cn=test", PrivateKey, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
            .CreateSelfSigned(DateTimeOffset.Now, DateTimeOffset.Now.AddDays(1))
            .Export(X509ContentType.Cert);

        return Convert.ToBase64String(certificate, Base64FormattingOptions.InsertLineBreaks);
    }

    private static string GenerateMockAccessToken()
    {
        var mockUser = new UserFaker(new Microsoft.AspNetCore.Identity.IdentityOptions()).Generate();
        return JwtTokenGenerator.Create(mockUser, Auth0Mock.Url!);
    }

    private static void MockAuthZeroEndpoints()
    {
        Auth0Mock
            .Given(Request.Create().WithPath("/.well-known/openid-configuration").UsingGet())
            .RespondWith(Response.Create().WithBody(
                JsonSerializer.Serialize(new
                {
                    issuer = Auth0Mock.Url,
                    jwks_uri = $"{Auth0Mock.Url}/.well-known/openid-configuration/jwks.json",
                    token_endpoint = $"{Auth0Mock.Url}/connect/token",
                })));

        Auth0Mock
            .Given(Request.Create().WithPath("/.well-known/openid-configuration/jwks.json").UsingGet())
            .RespondWith(Response.Create().WithBody(
                JsonSerializer.Serialize(new
                {
                    keys = new object[]
                    {
                        new
                        {
                            kty = "RSA",
                            x5c = new[] { GenerateCertificate() },
                            alg = "RS256"
                        }
                    }
                })));

        Auth0Mock
            .Given(Request.Create().WithPath("/connect/token").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(200).WithBody(
                JsonSerializer.Serialize(new
                {
                    access_token = new string('*', 20),
                    expires_in = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeMilliseconds()
                })));

        Auth0Mock
            .Given(Request.Create().WithPath("/oauth/token").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(200).WithBody(
                JsonSerializer.Serialize(new
                {
                    access_token = GenerateMockAccessToken(),
                    refresh_token = "mock_refresh_token_67890",
                    expires_in = 3600,
                    token_type = "Bearer"
                })));

        Auth0Mock
            .Given(Request.Create().WithPath("/authorize").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(302)
                .WithCallback(request =>
                {
                    var state = request.Query?["state"].FirstOrDefault();
                    var redirectUri = request.Query?["redirect_uri"].FirstOrDefault();

                    var location = $"{redirectUri}?code=mock_authorization_code&state={state}";
                    return new ResponseMessage
                    {
                        Headers = new Dictionary<string, WireMockList<string>>
                        {
                            ["Location"] = new WireMockList<string>(location)
                        }
                    };
                }));

        Auth0Mock
            .Given(Request.Create().WithPath("/v2/logout").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(302)
                .WithCallback(request =>
                {
                    var returnTo = request.Query?["returnTo"].FirstOrDefault();
                    return new ResponseMessage
                    {
                        Headers = new Dictionary<string, WireMockList<string>>
                        {
                            ["Location"] = new WireMockList<string>(returnTo ?? "/")
                        }
                    };
                }));
    }

    public async Task InitializeAsync()
    {
        if (!_initialized)
        {
            // Run migrations once when the factory is initialized
            using var scope = Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            await dbContext.Database.MigrateAsync();
            _initialized = true;
        }
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        // Clean up the test database
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        var dbName = conn.Database;
        await conn.ChangeDatabaseAsync("postgres"); // Switch to master DB

        await using var dropCommand = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{dbName}\" WITH (FORCE);", conn);
        await dropCommand.ExecuteNonQueryAsync();

        Auth0Mock.Stop();
        PrivateKey.Dispose();

        await base.DisposeAsync();
    }
}
