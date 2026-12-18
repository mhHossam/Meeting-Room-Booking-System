using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.Mapping;

namespace MeetingRoomBooking.BLL.Validators;

public static class BookingTimeSlotRules
{
    public static IReadOnlyList<string> ValidateTimeSlot(
        DateTime startTime,
        DateTime endTime,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        DateTime officeStart = BookingTimeHelper.ToOfficeTime(startTime, timeProvider);
        DateTime officeEnd = BookingTimeHelper.ToOfficeTime(endTime, timeProvider);

        if (officeEnd <= officeStart)
        {
            return [BookingErrorMessages.InvalidTimeRange];
        }

        List<string> errors = [];

        if (officeStart.Date != officeEnd.Date)
        {
            errors.Add(BookingErrorMessages.SameDayRequired);
        }

        DateTime currentOfficeTime = BookingTimeHelper.GetCurrentOfficeTime(timeProvider);
        if (officeStart < currentOfficeTime)
        {
            errors.Add(BookingErrorMessages.BookingInPast);
        }

        bool startsWithinWorkingHours =
            officeStart.TimeOfDay >= BookingTimeConstants.WorkingDayStart &&
            officeStart.TimeOfDay < BookingTimeConstants.WorkingDayEnd;

        bool endsWithinWorkingHours =
            officeEnd.TimeOfDay > BookingTimeConstants.WorkingDayStart &&
            officeEnd.TimeOfDay <= BookingTimeConstants.WorkingDayEnd;

        if (!startsWithinWorkingHours || !endsWithinWorkingHours)
        {
            errors.Add(BookingErrorMessages.OutsideWorkingHours);
        }

        TimeSpan maxDuration = TimeSpan.FromHours(BookingConstants.MaximumDurationHours);
        if (officeEnd - officeStart > maxDuration)
        {
            errors.Add(BookingErrorMessages.MaximumDurationExceeded);
        }

        return errors;
    }
}
