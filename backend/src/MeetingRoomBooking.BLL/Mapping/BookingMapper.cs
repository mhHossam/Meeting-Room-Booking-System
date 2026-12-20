using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.DAL.Entities;

namespace MeetingRoomBooking.BLL.Mapping;

public static class BookingMapper
{
    public static BookingResponseDto ToResponseDto(
        this Booking booking,
        string? roomNameOverride = null)
    {
        string roomName = roomNameOverride ?? booking.Room?.Name ?? string.Empty;

        return new BookingResponseDto(
            booking.Id,
            booking.RoomId,
            roomName,
            booking.Title,
            booking.BookedBy,
            booking.StartTime,
            booking.EndTime,
            booking.CreatedAt);
    }
}
