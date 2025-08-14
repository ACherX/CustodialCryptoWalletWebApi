using CustodialCryptoWalletWebApi.Application.Contracts;
using CustodialCryptoWalletWebApi.Infrastructure.Persistence;

namespace CustodialCryptoWalletWebApi.Infrastructure;

/// <summary>
/// Coordinates transactional work across repositories backed by <see cref="Persistence.AppDbContext"/>.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnitOfWork"/> class.
    /// </summary>
    public UnitOfWork(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <inheritdoc />
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return this.dbContext.SaveChangesAsync(cancellationToken);
    }
}




