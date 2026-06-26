using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Maza.Application.Common.Models;
using Maza.Application.Features.Bookings.Commands.CreateBooking;

namespace Maza.API.Controllers.v1;

[ApiController]
[Authorize]
[Route("api/v1/bookings")]
public sealed class BookingsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<BookingResponseDto>> Create(
        [FromBody] BookingRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateBookingCommand(request), cancellationToken);
        return CreatedAtAction(nameof(Create), new { id = result.BookingId }, result);
    }
}

