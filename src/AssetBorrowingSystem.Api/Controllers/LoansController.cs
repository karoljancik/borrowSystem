using AssetBorrowingSystem.Application.Loans.Commands;
using AssetBorrowingSystem.Application.Loans.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AssetBorrowingSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly IMediator _mediator;

    public LoansController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutAssetCommand command)
    {
        var loanId = await _mediator.Send(command);
        return Ok(new { LoanId = loanId });
    }

    [HttpPost("{id}/return")]
    public async Task<IActionResult> Return(Guid id)
    {
        await _mediator.Send(new ReturnAssetCommand(id));
        return Ok();
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActiveLoans()
    {
        var activeLoans = await _mediator.Send(new GetActiveLoansQuery());
        return Ok(activeLoans);
    }
}
