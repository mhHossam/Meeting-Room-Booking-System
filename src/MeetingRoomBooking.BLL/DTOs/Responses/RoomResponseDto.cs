namespace MeetingRoomBooking.BLL.DTOs.Responses;

public sealed record RoomResponseDto(
    int Id,
    string Name,
    int Capacity,
    int Floor);
