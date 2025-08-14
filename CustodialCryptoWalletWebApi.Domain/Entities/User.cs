using System.ComponentModel.DataAnnotations;

namespace CustodialCryptoWalletWebApi.Domain.Entities;

public sealed class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    // Monetary values should use decimal to avoid floating-point errors
    public decimal Balance { get; set; } = 0m;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    // Optimistic concurrency token
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    public ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();
}




