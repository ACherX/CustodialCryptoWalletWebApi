using System.ComponentModel.DataAnnotations;

namespace CustodialCryptoWalletWebApi.Application.DTOs;

/// <summary>
/// Request payload to create a new user.
/// </summary>
public sealed class CreateUserRequest
{
    /// <summary>User e-mail.</summary>
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;
}

/// <summary>
/// Response model returned after user creation.
/// </summary>
public sealed class CreateUserResponse
{
    /// <summary>Identifier of the user.</summary>
    public Guid UserId { get; set; }
    /// <summary>User e-mail.</summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>Current balance.</summary>
    public decimal Balance { get; set; }
}

/// <summary>
/// Response model for balance queries.
/// </summary>
public sealed class BalanceResponse
{
    /// <summary>Identifier of the user.</summary>
    public Guid UserId { get; set; }
    /// <summary>Current balance.</summary>
    public decimal Balance { get; set; }
}

/// <summary>
/// Request payload that carries a monetary amount.
/// </summary>
public sealed class AmountRequest
{
    /// <summary>Positive amount.</summary>
    [Range(typeof(decimal), "0.00000001", "79228162514264337593543950335", ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }
}

/// <summary>
/// Response model returned after a balance mutation (deposit/withdraw).
/// </summary>
public sealed class MutationResponse
{
    /// <summary>Identifier of the user.</summary>
    public Guid UserId { get; set; }
    /// <summary>New user balance after the operation.</summary>
    public decimal NewBalance { get; set; }
}




