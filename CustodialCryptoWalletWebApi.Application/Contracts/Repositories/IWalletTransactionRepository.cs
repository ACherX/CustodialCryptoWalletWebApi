using CustodialCryptoWalletWebApi.Domain.Entities;

namespace CustodialCryptoWalletWebApi.Application.Contracts.Repositories;

/// <summary>
/// Repository for recording and querying wallet transactions.
/// </summary>
public interface IWalletTransactionRepository
{
    /// <summary>Persists a new wallet transaction.</summary>
    Task AddAsync(WalletTransaction transaction, CancellationToken cancellationToken = default);

    /// <summary>Returns recent transactions for a user.</summary>
    Task<IReadOnlyList<WalletTransaction>> GetByUserAsync(Guid userId, int take = 100, CancellationToken cancellationToken = default);
}




