using System.Security.Cryptography;
using System.Text;

namespace Astera.Api.Helpers;

/// <summary>
/// Helper for generating PKCE (Proof Key for Code Exchange) parameters.
/// </summary>
public static class PkceHelper
{
    /// <summary>
    /// Generates a cryptographically secure code verifier.
    /// RFC 7636 requires 43-128 characters from the unreserved character set.
    /// </summary>
    public static string GenerateCodeVerifier()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~";
        var bytes = new byte[43]; // Generate 43 bytes for 43 characters
        RandomNumberGenerator.Fill(bytes);

        var result = new StringBuilder(43);
        foreach (var b in bytes)
        {
            result.Append(chars[b % chars.Length]);
        }

        return result.ToString();
    }

    /// <summary>
    /// Generates a code challenge from a code verifier using SHA256.
    /// </summary>
    public static string GenerateCodeChallenge(string codeVerifier)
    {
        var bytes = Encoding.UTF8.GetBytes(codeVerifier);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}
