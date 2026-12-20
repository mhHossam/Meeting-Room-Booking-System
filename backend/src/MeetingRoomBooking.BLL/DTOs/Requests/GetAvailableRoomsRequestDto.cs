namespace MeetingRoomBooking.BLL.DTOs.Requests;

public sealed record GetAvailableRoomsRequestDto(
    DateTime StartTime,
    DateTime EndTime,
    int MinCapacity = 1) : ITimeSlotRequest;
