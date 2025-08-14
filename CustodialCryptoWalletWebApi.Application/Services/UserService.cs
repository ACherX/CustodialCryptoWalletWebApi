using CustodialCryptoWalletWebApi.Application.Contracts;
using CustodialCryptoWalletWebApi.Application.Contracts.Repositories;
using CustodialCryptoWalletWebApi.Application.DTOs;
using CustodialCryptoWalletWebApi.Domain.Entities;
using CustodialCryptoWalletWebApi.Domain.Enums;
using CustodialCryptoWalletWebApi.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace CustodialCryptoWalletWebApi.Application.Services;

/// <summary>
/// Implements core wallet operations: create user, get balance, deposit, and withdraw.
/// </summary>
public sealed class UserService : IUserService
{
    private readonly IUserRepository userRepository;
    private readonly IWalletTransactionRepository transactionRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly ILogger<UserService> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserService"/> class.
    /// </summary>
    public UserService(
        IUserRepository userRepository,
        IWalletTransactionRepository transactionRepository,
        IUnitOfWork unitOfWork,
        ILogger<UserService> logger)
    {
        this.userRepository = userRepository;
        this.transactionRepository = transactionRepository;
        this.unitOfWork = unitOfWork;
        this.logger = logger;
    }

    /// <inheritdoc />
    public async Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await this.userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
        {
            return new CreateUserResponse { UserId = existing.Id, Email = existing.Email, Balance = existing.Balance };
        }

        var user = new User
        {
            Email = request.Email,
            Balance = 0m
        };

        await this.userRepository.AddAsync(user, cancellationToken);
        await this.unitOfWork.SaveChangesAsync(cancellationToken);
        this.logger.LogInformation("User created: {UserId} {Email}", user.Id, user.Email);

        return new CreateUserResponse { UserId = user.Id, Email = user.Email, Balance = user.Balance };
    }

    /// <inheritdoc />
    public async Task<BalanceResponse> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await this.userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new KeyNotFoundException("User not found");
        }
        return new BalanceResponse { UserId = user.Id, Balance = user.Balance };
    }

    /// <inheritdoc />
    public async Task<MutationResponse> DepositAsync(Guid userId, AmountRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(request.Amount), "Amount must be greater than 0");
        }

        var user = await this.userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new KeyNotFoundException("User not found");
        }

        user.Balance += request.Amount;

        var tx = new WalletTransaction
        {
            UserId = user.Id,
            Type = TransactionType.Deposit,
            Amount = request.Amount,
            BalanceAfter = user.Balance,
        };
        await this.transactionRepository.AddAsync(tx, cancellationToken);
        await this.unitOfWork.SaveChangesAsync(cancellationToken);
        this.logger.LogInformation("Deposit {Amount} to {UserId}, new balance {Balance}", request.Amount, user.Id, user.Balance);

        return new MutationResponse { UserId = user.Id, NewBalance = user.Balance };
    }

    /// <inheritdoc />
    public async Task<MutationResponse> WithdrawAsync(Guid userId, AmountRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(request.Amount), "Amount must be greater than 0");
        }

        var user = await this.userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new KeyNotFoundException("User not found");
        }

        if (user.Balance < request.Amount)
        {
            string errMsg = $"Withdrawal failed for {user.Id}: insufficient funds";
            throw new InsufficientFundsException(errMsg);
        }

        user.Balance -= request.Amount;

        var tx = new WalletTransaction
        {
            UserId = user.Id,
            Type = TransactionType.Withdrawal,
            Amount = request.Amount,
            BalanceAfter = user.Balance,
        };
        await this.transactionRepository.AddAsync(tx, cancellationToken);
        await this.unitOfWork.SaveChangesAsync(cancellationToken);
        this.logger.LogInformation("Withdraw {Amount} from {UserId}, new balance {Balance}", request.Amount, user.Id, user.Balance);

        return new MutationResponse { UserId = user.Id, NewBalance = user.Balance };
    }
}




