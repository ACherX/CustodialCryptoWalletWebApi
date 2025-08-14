namespace CustodialCryptoWalletWebApi.Domain.Exceptions;

public sealed class InsufficientFundsException : Exception
{
    public InsufficientFundsException() : base("Insufficient funds") { }
    public InsufficientFundsException(string message) : base(message) { }
}




