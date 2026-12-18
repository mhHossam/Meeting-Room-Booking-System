namespace MeetingRoomBooking.BLL.DTOs.Responses;

public sealed record BookingResponseDto(
    int Id,
    int RoomId,
    string RoomName,
    string Title,
    string BookedBy,
    DateTime StartTime,
    DateTime EndTime,
    DateTime CreatedAt);
