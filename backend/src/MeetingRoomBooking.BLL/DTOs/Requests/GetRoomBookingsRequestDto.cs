namespace MeetingRoomBooking.BLL.DTOs.Requests;

public sealed record GetRoomBookingsRequestDto(
    int RoomId,
    DateOnly Date);
