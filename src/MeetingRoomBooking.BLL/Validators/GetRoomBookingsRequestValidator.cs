using FluentValidation;
using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Requests;

namespace MeetingRoomBooking.BLL.Validators;

public sealed class GetRoomBookingsRequestValidator : AbstractValidator<GetRoomBookingsRequestDto>
{
    public GetRoomBookingsRequestValidator()
    {
        RuleFor(request => request.Date)
            .NotEqual(default(DateOnly))
            .WithMessage(BookingErrorMessages.InvalidBookingDate);
    }
}
