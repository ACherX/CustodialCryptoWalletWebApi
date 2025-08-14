using CustodialCryptoWalletWebApi.Application.DTOs;

namespace CustodialCryptoWalletWebApi.Application.Services;

/// <summary>
/// Business service for user and wallet operations.
/// </summary>
public interface IUserService
{
    /// <summary>Registers a new user or returns existing one by e-mail.</summary>
    Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    /// <summary>Returns user's current balance.</summary>
    Task<BalanceResponse> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default);
    /// <summary>Increases user's balance by the specified amount.</summary>
    Task<MutationResponse> DepositAsync(Guid userId, AmountRequest request, CancellationToken cancellationToken = default);
    /// <summary>Decreases user's balance by the specified amount if there are sufficient funds.</summary>
    Task<MutationResponse> WithdrawAsync(Guid userId, AmountRequest request, CancellationToken cancellationToken = default);
}




