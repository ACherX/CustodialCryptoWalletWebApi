using CustodialCryptoWalletWebApi.Application.DTOs;
using CustodialCryptoWalletWebApi.Application.Services;
using CustodialCryptoWalletWebApi.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CustodialCryptoWalletWebApi.Api.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService userService;
    private readonly ILogger<UsersController> logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        this.userService = userService;
        this.logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateUserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await this.userService.CreateUserAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetBalance), new { userId = result.UserId }, result);
    }

    [HttpGet("{userId:guid}/balance")]
    [ProducesResponseType(typeof(BalanceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBalance([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var result = await this.userService.GetBalanceAsync(userId, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{userId:guid}/deposit")]
    [ProducesResponseType(typeof(MutationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deposit([FromRoute] Guid userId, [FromBody] AmountRequest request, CancellationToken cancellationToken)
    {
        var result = await this.userService.DepositAsync(userId, request, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{userId:guid}/withdraw")]
    [ProducesResponseType(typeof(MutationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Withdraw([FromRoute] Guid userId, [FromBody] AmountRequest request, CancellationToken cancellationToken)
    {
        var result = await this.userService.WithdrawAsync(userId, request, cancellationToken);
        return Ok(result);
    }
}




