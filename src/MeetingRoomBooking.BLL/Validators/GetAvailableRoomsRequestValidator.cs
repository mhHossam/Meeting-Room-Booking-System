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

        RuleFor(request => request)
            .Custom((request, context) =>
            {
                IReadOnlyList<string> timeErrors = BookingTimeSlotRules.ValidateTimeSlot(
                    request.StartTime,
                    request.EndTime,
                    timeProvider);

                foreach (string error in timeErrors)
                {
                    context.AddFailure(nameof(GetAvailableRoomsRequestDto.StartTime), error);
                }
            });
    }
}
