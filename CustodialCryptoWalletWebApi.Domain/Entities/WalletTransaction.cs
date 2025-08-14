using System.ComponentModel.DataAnnotations;
using CustodialCryptoWalletWebApi.Domain.Enums;

namespace CustodialCryptoWalletWebApi.Domain.Entities;

public sealed class WalletTransaction
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid UserId { get; set; }

    public User? User { get; set; }

    [Required]
    public TransactionType Type { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Amount { get; set; }

    public decimal BalanceAfter { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}


