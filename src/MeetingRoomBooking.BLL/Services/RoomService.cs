using FluentValidation;
using FluentValidation.Results;
using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Requests;
using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.BLL.Exceptions;
using MeetingRoomBooking.BLL.Interfaces.Services;
using MeetingRoomBooking.BLL.Mapping;
using MeetingRoomBooking.DAL.Entities;
using MeetingRoomBooking.DAL.Interfaces;

namespace MeetingRoomBooking.BLL.Services;

public sealed class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IValidator<GetRoomBookingsRequestDto> _getRoomBookingsValidator;
    private readonly TimeProvider _timeProvider;

    public RoomService(
        IRoomRepository roomRepository,
        IBookingRepository bookingRepository,
        IValidator<GetRoomBookingsRequestDto> getRoomBookingsValidator,
        TimeProvider timeProvider)
    {
        _roomRepository = roomRepository;
        _bookingRepository = bookingRepository;
        _getRoomBookingsValidator = getRoomBookingsValidator;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<RoomResponseDto>> GetAllRoomsAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Room> rooms = await _roomRepository.GetAllAsync(cancellationToken);
        return rooms.Select(room => room.ToResponseDto()).ToList();
    }

    public async Task<IReadOnlyList<BookingResponseDto>> GetRoomBookingsByDateAsync(
        GetRoomBookingsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidationResult validationResult = await _getRoomBookingsValidator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            List<string> errors = validationResult.Errors
                .Select(error => error.ErrorMessage)
                .Distinct()
                .ToList();

            throw new BookingValidationException(errors);
        }

        bool roomExists = await _roomRepository.ExistsAsync(request.RoomId, cancellationToken);
        if (!roomExists)
        {
            throw new EntityNotFoundException(BookingErrorMessages.RoomNotFound);
        }

        (DateTime rangeStartUtc, DateTime rangeEndUtc) = BookingTimeHelper.GetOfficeDayUtcRange(
            request.Date,
            _timeProvider);

        IReadOnlyList<Booking> bookings = await _bookingRepository.GetByRoomAndDateRangeAsync(
            request.RoomId,
            rangeStartUtc,
            rangeEndUtc,
            cancellationToken);

        return bookings
            .Select(booking => booking.ToResponseDto(_timeProvider))
            .ToList();
    }
}
