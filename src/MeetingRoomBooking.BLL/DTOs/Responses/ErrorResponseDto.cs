namespace MeetingRoomBooking.BLL.DTOs.Responses;

public sealed record ErrorResponseDto(
    int StatusCode,
    string Message,
    IReadOnlyList<string>? Errors = null);
