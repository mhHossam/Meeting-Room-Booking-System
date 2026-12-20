namespace MeetingRoomBooking.BLL.DTOs.Requests;

public interface ITimeSlotRequest
{
    DateTime StartTime { get; }

    DateTime EndTime { get; }
}
