using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using Astera.Api.Data;
using Astera.Api.Models.Entities;
using Astera.Tests.Integration.Fakers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Respawn;

namespace Astera.Tests.Integration;


[Collection("Integration Tests")]
public partial class TestBase : IAsyncLifetime
{
    protected readonly ApplicationFactory Factory;
    protected readonly DatabaseContext DbContext;
    protected readonly IdentityOptions IdentityOptions;

    private readonly IServiceScope _scope;
    private Respawner _respawner = null!;

    protected TestBase(ApplicationFactory factory)
    {
        Factory = factory;
        _scope = Factory.Services.CreateScope();

        DbContext = _scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        IdentityOptions = _scope.ServiceProvider.GetRequiredService<IOptions<IdentityOptions>>().Value;
    }

    /// <summary>
    /// Creates an HttpClient for testing endpoints.
    /// </summary>
    /// <param name="user">
    /// If null, returns an unauthenticated client.
    /// If provided, returns a client authenticated as the specific user using JWT Bearer tokens.
    /// Use this for testing with pre-existing users that are already seeded in the database.
    /// </param>
    /// <returns>An HttpClient configured for the specified authentication scenario.</returns>
    protected HttpClient GetClient(AppUser? user = null)
    {
        var client = Factory.CreateClient(new() { AllowAutoRedirect = false });

        if (user is not null)
        {
            var token = JwtTokenGenerator.Create(user, ApplicationFactory.Auth0Mock.Url!);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    /// <summary>
    /// Creates an authenticated HttpClient using the BFF session-based authentication flow.
    /// This method performs the complete OAuth2/OIDC login flow with Auth0 mock and returns
    /// a client with a valid session cookie that can access protected endpoints.
    /// 
    /// Note: The authenticated user will be a new user that requires onboarding before
    /// accessing most protected endpoints (will return 403 Forbidden until onboarded).
    /// </summary>
    /// <returns>An HttpClient authenticated via BFF session with a valid session cookie.</returns>
    protected async Task<HttpClient> GetAuthenticatedBffClientAsync()
    {
        var client = GetClient();

        var loginResponse = await client.GetAsync(GlobalConstants.Routes.BffLoginFullPath);
        var authUrl = loginResponse.Headers.Location!.ToString();

        var stateMatch = AuthenticatedBffClientStateRegex().Match(authUrl);
        var state = stateMatch.Groups[1].Value;

        var callbackResponse = await client.GetAsync($"{GlobalConstants.Routes.BffLoginCallbackFullPath}?code=mock_authorization_code&state={state}");
        callbackResponse.StatusCode.Should().Be(HttpStatusCode.Redirect);

        if (callbackResponse.Headers.TryGetValues("Set-Cookie", out var cookies))
        {
            foreach (var cookie in cookies)
            {
                if (cookie.Contains(GlobalConstants.SessionIdCookieName))
                {
                    var cookieValue = cookie.Split(';')[0];
                    client.DefaultRequestHeaders.Add("Cookie", cookieValue);
                    break;
                }
            }
        }

        return client;
    }

    protected AppUser CreateUser(bool isBanned = false)
    {
        return new UserFaker(IdentityOptions, isBanned).Generate();
    }

    protected List<AppUser> CreateUsers(int count)
    {
        return new UserFaker(IdentityOptions).Generate(count);
    }

    protected async Task SeedData(params AppUser[] users)
    {
        await DbContext.Users.AddRangeAsync(users);
        await DbContext.SaveChangesAsync();
    }

    public async Task InitializeAsync()
    {
        var connection = DbContext.Database.GetDbConnection();
        await connection.OpenAsync();

        _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public"]
        });
    }

    public async Task DisposeAsync()
    {
        var connection = DbContext.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync();

        await _respawner.ResetAsync(connection);

        if (_scope is IAsyncDisposable asyncDisposableScope)
        {
            await asyncDisposableScope.DisposeAsync();
        }
        else
        {
            _scope.Dispose();
        }
    }

    [GeneratedRegex(@"state=([^&]+)")]
    private static partial Regex AuthenticatedBffClientStateRegex();
}
