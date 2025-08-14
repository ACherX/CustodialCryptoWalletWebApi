using CustodialCryptoWalletWebApi.Application.Contracts.Repositories;
using CustodialCryptoWalletWebApi.Domain.Entities;
using CustodialCryptoWalletWebApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CustodialCryptoWalletWebApi.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IWalletTransactionRepository"/>.
/// </summary>
public sealed class WalletTransactionRepository : IWalletTransactionRepository
{
    private readonly AppDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="WalletTransactionRepository"/> class.
    /// </summary>
    public WalletTransactionRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task AddAsync(WalletTransaction transaction, CancellationToken cancellationToken = default)
    {
        await this.dbContext.WalletTransactions.AddAsync(transaction, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<WalletTransaction>> GetByUserAsync(Guid userId, int take = 100, CancellationToken cancellationToken = default)
    {
        return await this.dbContext.WalletTransactions
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}




