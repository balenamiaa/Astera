using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Astera.Api;
using Astera.Api.Models.Entities;
using Microsoft.IdentityModel.Tokens;

namespace Astera.Tests.Integration;

public static class JwtTokenGenerator
{
    private static readonly JwtSecurityTokenHandler TokenHandler = new();

    public static string Create(AppUser user, string authorityUrl, string audience = "dummy-audience")
    {
        var now = DateTime.UtcNow;
        var signingCredentials = new SigningCredentials(
            new RsaSecurityKey(ApplicationFactory.PrivateKey),
            SecurityAlgorithms.RsaSha256);

        var descriptor = new SecurityTokenDescriptor
        {
            IssuedAt = now,
            NotBefore = now,
            Audience = audience,
            Issuer = authorityUrl,
            Expires = now.AddMinutes(15),
            SigningCredentials = signingCredentials,
            Claims = new Dictionary<string, object>()
        };

        var authZeroId = user.Claims?.First(c => c.ClaimType == GlobalConstants.ClaimTypes.AuthZeroId).ClaimValue;

        if (string.IsNullOrEmpty(authZeroId))
            throw new Exception("Auth zero id is missing.");

        descriptor.Claims.Add(ClaimTypes.NameIdentifier, authZeroId);
        descriptor.Claims.Add(ClaimTypes.Email, user.Email);

        var token = TokenHandler.CreateToken(descriptor);
        return TokenHandler.WriteToken(token);
    }
}
