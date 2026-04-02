using AssetBorrowingSystem.Application.Reservations.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AssetBorrowingSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReservationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationCommand command)
    {
        var reservationId = await _mediator.Send(command);
        return Ok(new { ReservationId = reservationId });
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelReservation(Guid id)
    {
        await _mediator.Send(new CancelReservationCommand(id));
        return Ok();
    }
}
