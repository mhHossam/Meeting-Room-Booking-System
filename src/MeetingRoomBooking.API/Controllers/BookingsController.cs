using MeetingRoomBooking.BLL.DTOs.Requests;
using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.BLL.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.API.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        ArgumentNullException.ThrowIfNull(bookingService);
        _bookingService = bookingService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookingResponseDto>> CreateBooking(
        [FromBody] CreateBookingRequestDto request,
        CancellationToken cancellationToken)
    {
        BookingResponseDto createdBooking = await _bookingService.CreateBookingAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(RoomsController.GetRoomBookings),
            "Rooms",
            new
            {
                id = createdBooking.RoomId,
                date = DateOnly.FromDateTime(createdBooking.StartTime).ToString("yyyy-MM-dd")
            },
            createdBooking);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelBooking(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        await _bookingService.CancelBookingAsync(id, cancellationToken);
        return NoContent();
    }
}
