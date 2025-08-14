using CustodialCryptoWalletWebApi.Domain.Entities;

namespace CustodialCryptoWalletWebApi.Application.Contracts.Repositories;

/// <summary>
/// Repository for accessing and mutating <see cref="User"/> entities.
/// </summary>
public interface IUserRepository
{
    /// <summary>Gets a user by identifier.</summary>
    Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Gets a user by e-mail.</summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Adds a new user to the persistence store.</summary>
    Task AddAsync(User user, CancellationToken cancellationToken = default);
}




