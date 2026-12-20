using MeetingRoomBooking.BLL.DTOs.Requests;
using MeetingRoomBooking.BLL.DTOs.Responses;

namespace MeetingRoomBooking.BLL.Services.RoomService;

public interface IRoomService
{
    Task<IReadOnlyList<RoomResponseDto>> GetAllRoomsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BookingResponseDto>> GetRoomBookingsByDateAsync(
        GetRoomBookingsRequestDto request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RoomResponseDto>> GetAvailableRoomsAsync(
        GetAvailableRoomsRequestDto request,
        CancellationToken cancellationToken = default);
}
