using FluentValidation;
using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Requests;

namespace MeetingRoomBooking.BLL.Validators;

internal sealed class TimeSlotValidator : AbstractValidator<ITimeSlotRequest>
{
    public TimeSlotValidator(TimeProvider timeProvider)
    {
        RuleFor(request => request.EndTime)
            .GreaterThan(request => request.StartTime)
            .WithMessage(BookingErrorMessages.InvalidTimeRange);

        When(request => request.EndTime > request.StartTime, () =>
        {
            RuleFor(request => request.StartTime)
                .GreaterThanOrEqualTo(_ => timeProvider.GetLocalNow().DateTime)
                .WithMessage(BookingErrorMessages.BookingInPast);

            RuleFor(request => request.EndTime)
                .Must((request, endTime) => request.StartTime.Date == endTime.Date)
                .WithMessage(BookingErrorMessages.SameDayRequired)
                .Must((request, endTime) => IsWithinWorkingHours(request.StartTime, endTime))
                .WithMessage(BookingErrorMessages.OutsideWorkingHours)
                .Must((request, endTime) =>
                    endTime - request.StartTime <= TimeSpan.FromHours(BookingConstants.MaximumDurationHours))
                .WithMessage(BookingErrorMessages.MaximumDurationExceeded);
        });
    }

    private static bool IsWithinWorkingHours(DateTime startTime, DateTime endTime)
    {
        bool startsWithinWorkingHours =
            startTime.TimeOfDay >= BookingTimeConstants.WorkingDayStart &&
            startTime.TimeOfDay < BookingTimeConstants.WorkingDayEnd;

        bool endsWithinWorkingHours =
            endTime.TimeOfDay > BookingTimeConstants.WorkingDayStart &&
            endTime.TimeOfDay <= BookingTimeConstants.WorkingDayEnd;

        return startsWithinWorkingHours && endsWithinWorkingHours;
    }
}
