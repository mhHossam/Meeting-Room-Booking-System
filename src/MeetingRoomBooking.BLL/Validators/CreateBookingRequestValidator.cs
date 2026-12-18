using FluentValidation;
using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Requests;

namespace MeetingRoomBooking.BLL.Validators;

public sealed class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequestDto>
{
    public CreateBookingRequestValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        RuleFor(request => request.RoomId)
            .GreaterThan(0)
            .WithMessage(BookingErrorMessages.InvalidRoomId);

        RuleFor(request => request.Title)
            .Cascade(CascadeMode.Stop)
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage(BookingErrorMessages.TitleRequired)
            .Must(title => title.Trim().Length <= BookingConstants.MaxBookingTitleLength)
            .WithMessage(BookingErrorMessages.TitleTooLong);

        RuleFor(request => request.BookedBy)
            .Cascade(CascadeMode.Stop)
            .Must(bookedBy => !string.IsNullOrWhiteSpace(bookedBy))
            .WithMessage(BookingErrorMessages.BookedByRequired)
            .Must(bookedBy => bookedBy.Trim().Length <= BookingConstants.MaxBookedByLength)
            .WithMessage(BookingErrorMessages.BookedByTooLong);

        RuleFor(request => request)
            .Custom((request, context) =>
            {
                IReadOnlyList<string> timeErrors = BookingTimeSlotRules.ValidateTimeSlot(
                    request.StartTime,
                    request.EndTime,
                    timeProvider);

                foreach (string error in timeErrors)
                {
                    context.AddFailure(nameof(CreateBookingRequestDto.StartTime), error);
                }
            });
    }
}
