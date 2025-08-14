namespace CustodialCryptoWalletWebApi.Application.Contracts;

/// <summary>
/// Defines a unit of work that coordinates the writing out of changes.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Persists all pending changes to the data store.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Total number of state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}




