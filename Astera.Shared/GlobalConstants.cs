namespace Astera.Shared;

public static class GlobalConstants
{
    public const string AppName = "astera-api";

    /// <summary>
    /// Cookie that carries the BFF session identifier exchanged between browser and API.
    /// The identifier maps to <see cref="Astera.Api.Models.BffSessionData"/> stored in Redis.
    /// </summary>
    public const string SessionIdCookieName = "astera_bff_session";

    public const string BffHttpClientName = "BffTokenRefresh";
    public static readonly TimeSpan LoginHandshakeDataExpiration = TimeSpan.FromMinutes(5);

    /// <summary>
    /// How long BFF session data should live in Redis when we have a refresh token.
    /// This should align with or be longer than the refresh token lifetime.
    /// </summary>
    public static readonly TimeSpan SessionDataExpiration = TimeSpan.FromDays(30);

    public static class ClaimTypes
    {
        public const string AuthZeroId = "auth0_id";
    }


    public static class Routes
    {
        public const string ApiVersion = "v1";
        public const string Status = "status";
        public const string Self = "self";

        public const string UsersGroup = "users";
        public const string AuthGroup = "auth";
        public const string BffAuthGroup = "bff/auth";

        public const string OnboardUser = "onboard";
        public const string BffLogin = "login";
        public const string BffLoginCallback = "login/callback";
        public const string BffLogout = "logout";

        public const string BffLoginFullPath = $"/{BffAuthGroup}/{BffLogin}";
        public const string BffLoginCallbackFullPath = $"/{BffAuthGroup}/{BffLoginCallback}";
        public const string BffLogoutFullPath = $"/{BffAuthGroup}/{BffLogout}";

        public const string OnboardUserFullPath = $"/api/{ApiVersion}/{UsersGroup}/{OnboardUser}";
        public const string SelfFullPath = $"/api/{ApiVersion}/{Self}";
        public const string StatusFullPath = $"/api/{ApiVersion}/{Status}";
        public const string UsersFullPath = $"/api/{ApiVersion}/{UsersGroup}";

        public const string VerifyEmailPage = "/VerifyEmail";
        public const string OnboardPage = "/Onboard";

        public const string NotFoundFullPath = "/404";
    }
}
