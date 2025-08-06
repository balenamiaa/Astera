using Astera.Api.Models.Entities;

namespace Astera.Api.Abstractions;

public interface IAuthZeroUserService
{
    /// <summary>
    /// Finds a user in the database by their Auth0 subject ID
    /// </summary>
    /// <param name="subjectId">The Auth0 subject ID from the JWT token</param>
    /// <param name="ct">Cancellation Token</param>
    /// <returns>The user if found, null otherwise</returns>
    Task<AppUser?> FindUserByAuthZeroSubjectAsync(string subjectId, CancellationToken ct = default);

    /// <summary>
    /// Checks if a user exists in the database by their Auth0 subject ID
    /// </summary>
    /// <param name="subjectId">The Auth0 subject ID from the JWT token</param>
    /// <param name="ct">Cancellation Token</param>
    /// <returns>true if exists, false otherwise</returns>
    Task<bool> UserExistsByAuthZeroSubjectAsync(string subjectId, CancellationToken ct = default);
}
