using FluentValidation;
using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Requests;

namespace MeetingRoomBooking.BLL.Validators;

public sealed class GetAvailableRoomsRequestValidator : AbstractValidator<GetAvailableRoomsRequestDto>
{
    public GetAvailableRoomsRequestValidator(TimeProvider timeProvider)
    {
        RuleFor(request => request.MinCapacity)
            .GreaterThanOrEqualTo(1)
            .WithMessage(BookingErrorMessages.InvalidMinCapacity);

        Include(new TimeSlotValidator(timeProvider));
    }
}
