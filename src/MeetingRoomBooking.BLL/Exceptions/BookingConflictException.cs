namespace MeetingRoomBooking.BLL.Exceptions;

public sealed class BookingConflictException : Exception
{
    public BookingConflictException(string message)
        : base(message)
    {
    }
}
