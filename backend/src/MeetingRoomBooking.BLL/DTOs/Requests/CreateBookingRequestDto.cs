namespace MeetingRoomBooking.BLL.DTOs.Requests;

public sealed record CreateBookingRequestDto(
    int RoomId,
    string Title,
    string BookedBy,
    DateTime StartTime,
    DateTime EndTime) : ITimeSlotRequest;
