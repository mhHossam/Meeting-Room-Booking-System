using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.DAL.Entities;

namespace MeetingRoomBooking.BLL.Mapping;

public static class BookingMapper
{
    public static BookingResponseDto ToResponseDto(
        this Booking booking,
        TimeProvider timeProvider,
        string? roomNameOverride = null)
    {
        ArgumentNullException.ThrowIfNull(booking);
        ArgumentNullException.ThrowIfNull(timeProvider);

        string roomName = roomNameOverride ?? booking.Room?.Name ?? string.Empty;

        return new BookingResponseDto(
            booking.Id,
            booking.RoomId,
            roomName,
            booking.Title,
            booking.BookedBy,
            BookingTimeHelper.ToOfficeTimeFromUtc(booking.StartTime, timeProvider),
            BookingTimeHelper.ToOfficeTimeFromUtc(booking.EndTime, timeProvider),
            booking.CreatedAt.Kind == DateTimeKind.Utc
                ? booking.CreatedAt
                : DateTime.SpecifyKind(booking.CreatedAt, DateTimeKind.Utc));
    }
}
