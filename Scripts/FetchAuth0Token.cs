#:package DotNetEnv

using DotNetEnv;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

DotNetEnv.Env.TraversePath().Load();


var clientId = Environment.GetEnvironmentVariable("Auth0__ClientId");
var clientSecret = Environment.GetEnvironmentVariable("Auth0__ClientSecret");
var audience = Environment.GetEnvironmentVariable("Auth0__Audience");
var authorityUrl = Environment.GetEnvironmentVariable("Auth0__AuthorityUrl");

if (string.IsNullOrEmpty(clientId))
{
    Console.WriteLine("Error: Auth0__ClientId environment variable is not set");
    return;
}

if (string.IsNullOrEmpty(clientSecret))
{
    Console.WriteLine("Error: Auth0__ClientSecret environment variable is not set");
    return;
}

if (string.IsNullOrEmpty(audience))
{
    Console.WriteLine("Error: Auth0__Audience environment variable is not set");
    return;
}

if (string.IsNullOrEmpty(authorityUrl))
{
    Console.WriteLine("Error: Auth0__AuthorityUrl environment variable is not set");
    return;
}

using var httpClient = new HttpClient();

var tokenEndpoint = $"{authorityUrl.TrimEnd('/')}/oauth/token";

var requestPayload = new
{
    client_id = clientId,
    client_secret = clientSecret,
    audience = audience,
    scope = "read:messages",
    grant_type = "client_credentials"
};

try
{
    Console.WriteLine($"Requesting token from: {tokenEndpoint}");

    var response = await httpClient.PostAsJsonAsync(tokenEndpoint, requestPayload);

    if (response.IsSuccessStatusCode)
    {
        var content = await response.Content.ReadAsStringAsync();
        Console.WriteLine("Token response:");
        Console.WriteLine(content);

        var jsonDocument = JsonDocument.Parse(content);
        var prettyJson = JsonSerializer.Serialize(jsonDocument, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine("\nFormatted response:");
        Console.WriteLine(prettyJson);
    }
    else
    {
        Console.WriteLine($"Error: {response.StatusCode}");
        var errorContent = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Error response: {errorContent}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Exception occurred: {ex.Message}");
}
