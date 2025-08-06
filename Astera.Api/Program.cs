using Astera.Api;
using Astera.Api.Extensions.Host;
using Astera.Api.Handlers;
using Astera.Api.Handlers.Auth;
using Astera.Api.Handlers.Users;
using Astera.Api.Helpers.ExceptionHandlers;
using Astera.Shared;
using FluentValidation;
using Serilog;
using Serilog.Core;


var envFile = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") switch
{
    "Development" => ".env.Development",
    "Production" => ".env.Production",
    "Testing" => ".env.Testing",
    _ => ".env"
};

DotNetEnv.Env.TraversePath().Load(envFile);

var builder = WebApplication.CreateBuilder(args);

builder
    .AddCache()
    .AddDatabase()
    .AddEnhancedLogging()
    .AddAuthenticationConfig();

builder.Services
    .AddRazorComponents()
    .AddInteractiveWebAssemblyComponents()
    .AddAuthenticationStateSerialization();

builder.Services.AddCascadingAuthenticationState();

builder.Services
    .AddIdentity()
    .AddJsonConfig()
    .AddDependencies()
    .AddOnboarding()
    .AddOpenApiConfig()
    .AddAuthorizationConfig()
    .AddBffAuthentication(builder.Environment)
    .AddHttpContextAccessor();

// Register validators that live in the shared project only.
builder.Services.AddValidatorsFromAssembly(typeof(Astera.Shared.AssemblyMarker).Assembly, ServiceLifetime.Scoped);

ValidatorOptions.Global.DefaultClassLevelCascadeMode = CascadeMode.Stop;
ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;

// Has to be explicitly enabled as it defaults to false in non-development environments.
builder.Services.PostConfigure<RouteHandlerOptions>(x => x.ThrowOnBadRequest = true);

var app = builder.Build();


switch (args)
{
    case var x when x.Contains("--migrate"):
        await Migrator.MigrateAsync(app);
        break;
    case var x when x.Contains("--seed"):
        await Migrator.SeedAsync(app);
        break;
    case var x when x.Contains("--clear-users"):
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<Astera.Api.Data.DatabaseContext>();
            foreach (var user in db.Users)
            {
                Log.Information($"Removing user {user.Id} {user.UserName}");
                db.Remove(user);
            }

            await db.SaveChangesAsync();
        }
        break;
    default:
        break;
}

switch (app.Environment)
{
    case { EnvironmentName: "Testing" }:
        app.UseScalarApiConfig();
        break;
    case { EnvironmentName: "Development" }:
        app.UseScalarApiConfig();
        app.UseWebAssemblyDebugging();
        app.UseHttpsRedirection();
        break;
    default:
        app.UseExceptionHandler("/Error", createScopeForErrors: true);
        app.UseHsts();
        app.UseHttpsRedirection();
        break;
}

app.UseRouting();
app.UseSerilogRequestLogging();
app.UseExtendedExceptionHandler();
app.UseBffAuthenticationMiddleware();
app.UseAuthentication();
app.UseOnboardingMiddleware();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets()
    .AllowAnonymous();

app.MapRazorComponents<Astera.Api.Web.Components.App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Astera.Web.AssemblyMarker).Assembly)
    .AllowAnonymous();

app.MapStatus();
app.MapAuth();
app.MapSelf();
app.MapUsers();

app.MapFallback("/api/{**path:nonfile}", () => Results.NotFound()).AllowAnonymous();

app.UseStatusCodePagesWithRedirects(GlobalConstants.Routes.NotFoundFullPath);

app.Run();

// Used to reference from tests.
// ReSharper disable once ClassNeverInstantiated.Global
public sealed partial class Program;
