using MeetingRoomBooking.BLL.DTOs.Requests;
using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.BLL.Services.RoomService;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.API.Controllers;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RoomResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RoomResponseDto>>> GetAllRooms(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<RoomResponseDto> rooms = await _roomService.GetAllRoomsAsync(cancellationToken);
        return Ok(rooms);
    }

    [HttpGet("available")]
    [ProducesResponseType(typeof(IReadOnlyList<RoomResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<RoomResponseDto>>> GetAvailableRooms(
        [FromQuery] GetAvailableRoomsRequestDto request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<RoomResponseDto> availableRooms = await _roomService.GetAvailableRoomsAsync(
            request,
            cancellationToken);

        return Ok(availableRooms);
    }

    [HttpGet("{id:int}/bookings")]
    [ProducesResponseType(typeof(IReadOnlyList<BookingResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<BookingResponseDto>>> GetRoomBookings(
        [FromRoute] int id,
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        GetRoomBookingsRequestDto request = new(id, date ?? default);
        IReadOnlyList<BookingResponseDto> bookings = await _roomService.GetRoomBookingsByDateAsync(
            request,
            cancellationToken);

        return Ok(bookings);
    }
}
