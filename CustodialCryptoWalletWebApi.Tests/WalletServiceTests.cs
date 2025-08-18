using CustodialCryptoWalletWebApi.Application.Contracts;
using CustodialCryptoWalletWebApi.Application.Contracts.Repositories;
using CustodialCryptoWalletWebApi.Application.DTOs;
using CustodialCryptoWalletWebApi.Application.Services;
using CustodialCryptoWalletWebApi.Domain.Entities;
using CustodialCryptoWalletWebApi.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace CustodialCryptoWalletWebApi.Tests;

[TestClass]
public sealed class WalletServiceTests
{
    private sealed class InMemoryUserRepository : IUserRepository
    {
        private readonly Dictionary<Guid, User> users = new();

        public Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            this.users[user.Id] = user;
            return Task.CompletedTask;
        }

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var user = this.users.Values.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(user);
        }

        public Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            this.users.TryGetValue(userId, out var user);
            return Task.FromResult(user);
        }
    }

    private sealed class InMemoryTransactionRepository : IWalletTransactionRepository
    {
        private readonly List<Domain.Entities.WalletTransaction> _txs = new();

        public Task AddAsync(Domain.Entities.WalletTransaction transaction, CancellationToken cancellationToken = default)
        {
            _txs.Add(transaction);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Domain.Entities.WalletTransaction>> GetByUserAsync(Guid userId, int take = 100, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Domain.Entities.WalletTransaction> result = _txs.Where(x => x.UserId == userId).Take(take).ToList();
            return Task.FromResult(result);
        }
    }

    private sealed class NoopUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);
    }

    [TestMethod]
    public async Task CreateUser_Then_Deposit_Then_Withdraw_Success()
    {
        var userRepo = new InMemoryUserRepository();
        var txRepo = new InMemoryTransactionRepository();
        var uow = new NoopUnitOfWork();
        var service = new UserService(userRepo, txRepo, uow, NullLogger<UserService>.Instance);

        var created = await service.CreateUserAsync(new CreateUserRequest { Email = "user@example.com" });
        Assert.IsNotNull(created);
        Assert.AreEqual(0m, created.Balance);

        var deposit = await service.DepositAsync(created.UserId, new AmountRequest { Amount = 10.5m });
        Assert.AreEqual(10.5m, deposit.NewBalance);

        var withdraw = await service.WithdrawAsync(created.UserId, new AmountRequest { Amount = 5m });
        Assert.AreEqual(5.5m, withdraw.NewBalance);
    }

    [TestMethod]
    public async Task Withdraw_Fails_When_Insufficient_Funds()
    {
        var userRepo = new InMemoryUserRepository();
        var txRepo = new InMemoryTransactionRepository();
        var uow = new NoopUnitOfWork();
        var service = new UserService(userRepo, txRepo, uow, NullLogger<UserService>.Instance);

        var created = await service.CreateUserAsync(new CreateUserRequest { Email = "user@example.com" });
        await Assert.ThrowsExactlyAsync<InsufficientFundsException>(() => service.WithdrawAsync(created.UserId, new AmountRequest { Amount = 1m }));
    }

    [TestMethod]
    public async Task Deposit_Fails_When_Amount_Zero_Or_Negative()
    {
        var userRepo = new InMemoryUserRepository();
        var txRepo = new InMemoryTransactionRepository();
        var uow = new NoopUnitOfWork();
        var service = new UserService(userRepo, txRepo, uow, NullLogger<UserService>.Instance);

        var created = await service.CreateUserAsync(new CreateUserRequest { Email = "user@example.com" });
        await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => service.DepositAsync(created.UserId, new AmountRequest { Amount = 0m }));
        await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => service.DepositAsync(created.UserId, new AmountRequest { Amount = -1m }));
    }
}




