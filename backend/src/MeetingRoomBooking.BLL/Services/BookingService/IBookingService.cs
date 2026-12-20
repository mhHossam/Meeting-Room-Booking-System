using MeetingRoomBooking.BLL.DTOs.Requests;
using MeetingRoomBooking.BLL.DTOs.Responses;

namespace MeetingRoomBooking.BLL.Services.BookingService;

public interface IBookingService
{
    Task<BookingResponseDto> CreateBookingAsync(
        CreateBookingRequestDto request,
        CancellationToken cancellationToken = default);

    Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default);
}
