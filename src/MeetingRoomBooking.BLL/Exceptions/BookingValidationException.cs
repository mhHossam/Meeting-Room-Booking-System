using MeetingRoomBooking.BLL.Constants;

namespace MeetingRoomBooking.BLL.Exceptions;

public sealed class BookingValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public BookingValidationException(string error)
        : base(error)
    {
        Errors = [error];
    }

    public BookingValidationException(IReadOnlyList<string> errors)
        : base(errors.Count == 1 ? errors[0] : BookingErrorMessages.ValidationFailed)
    {
        Errors = errors;
    }
}
