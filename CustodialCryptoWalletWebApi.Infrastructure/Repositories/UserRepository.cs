using CustodialCryptoWalletWebApi.Application.Contracts.Repositories;
using CustodialCryptoWalletWebApi.Domain.Entities;
using CustodialCryptoWalletWebApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CustodialCryptoWalletWebApi.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IUserRepository"/>.
/// </summary>
public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRepository"/> class.
    /// </summary>
    public UserRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <inheritdoc />
    public Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Return tracked entity so changes (e.g., Balance updates) are persisted on SaveChanges
        return this.dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return this.dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await this.dbContext.Users.AddAsync(user, cancellationToken);
    }
}




