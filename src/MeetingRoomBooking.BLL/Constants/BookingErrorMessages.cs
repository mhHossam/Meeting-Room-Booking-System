namespace MeetingRoomBooking.BLL.Constants;

public static class BookingErrorMessages
{
    public const string InvalidRoomId = "A valid room identifier is required.";
    public const string InvalidBookingDate = "A valid booking date is required.";
    public const string InvalidTimeRange = "End time must be greater than start time.";
    public const string SameDayRequired = "Booking must start and finish on the same calendar day.";
    public const string BookingInPast = "Booking cannot start in the past.";
    public const string BookingOverlap = "The selected room already has a booking during the requested time slot.";
    public const string OutsideWorkingHours = "Bookings must fall within working hours (08:00 to 20:00).";
    public const string MaximumDurationExceeded = "Booking duration cannot exceed 4 hours.";
    public const string RoomNotFound = "The selected room was not found.";
    public const string BookingNotFound = "The requested booking was not found.";
    public const string InvalidRoomCapacity = "The selected room must have a valid positive capacity.";
    public const string InvalidMinCapacity = "Minimum capacity must be at least 1.";
    public const string TitleRequired = "Booking title is required.";
    public const string TitleTooLong = "Booking title cannot exceed 150 characters.";
    public const string BookedByRequired = "Booked by (name or email) is required.";
    public const string BookedByTooLong = "Booked by cannot exceed 150 characters.";
    public const string ValidationFailed = "One or more validation errors occurred.";
    public const string UnexpectedServerError = "An unexpected error occurred while processing the request.";
}
