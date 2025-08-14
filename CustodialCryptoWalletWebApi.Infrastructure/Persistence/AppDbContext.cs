using CustodialCryptoWalletWebApi.Domain.Entities;
using CustodialCryptoWalletWebApi.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CustodialCryptoWalletWebApi.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context for the application.
/// </summary>
public sealed class AppDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppDbContext"/> class.
    /// </summary>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>Users table.</summary>
    public DbSet<User> Users => Set<User>();
    /// <summary>Wallet transactions table.</summary>
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Balance).HasPrecision(38, 18);
        });

        modelBuilder.Entity<WalletTransaction>(entity =>
        {
            entity.Property(t => t.Amount).HasPrecision(38, 18);
            entity.Property(t => t.BalanceAfter).HasPrecision(38, 18);
            entity.Property(t => t.Type).HasConversion<int>();

            entity.HasOne(t => t.User)
                  .WithMany(u => u.Transactions)
                  .HasForeignKey(t => t.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}




