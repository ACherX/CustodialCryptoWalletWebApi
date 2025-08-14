using CustodialCryptoWalletWebApi.Api.Extensions;
using CustodialCryptoWalletWebApi.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace CustodialCryptoWalletWebApi.Api;

/// <summary>
/// Centralized exception handler that converts exceptions into RFC 7807 ProblemDetails.
/// </summary>
public sealed class ExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ExceptionHandler> logger;
    private readonly ProblemDetailsFactory problemDetailsFactory;

    public ExceptionHandler(ILogger<ExceptionHandler> logger, ProblemDetailsFactory problemDetailsFactory)
    {
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        this.problemDetailsFactory = problemDetailsFactory ?? throw new ArgumentNullException(nameof(problemDetailsFactory));
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        (int statusCode, string title, LogLevel level) mapping = exception switch
        {
            InsufficientFundsException => (StatusCodes.Status400BadRequest, "Insufficient funds", LogLevel.Warning),
            ArgumentOutOfRangeException => (StatusCodes.Status400BadRequest, "Invalid input", LogLevel.Warning),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not found", LogLevel.Information),
            _ => (StatusCodes.Status500InternalServerError, "Server error", LogLevel.Error)
        };

        string errDescription = exception.GetDescription();

        logger.Log(
            mapping.level, 
            mapping.statusCode == StatusCodes.Status500InternalServerError ? exception: null, // log technical details for unexpected exceptions only
            "{Title}: {Message}", 
            mapping.title, errDescription);

        var problem = problemDetailsFactory.CreateProblemDetails(
            httpContext,
            statusCode: mapping.statusCode,
            title: mapping.title,
            detail: errDescription
        );
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        await Results.Problem(problem).ExecuteAsync(httpContext);

        return true;
    }
}


