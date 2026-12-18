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

public sealed class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly IValidator<CreateBookingRequestDto> _createBookingValidator;
    private readonly TimeProvider _timeProvider;

    public BookingService(
        IBookingRepository bookingRepository,
        IRoomRepository roomRepository,
        IValidator<CreateBookingRequestDto> createBookingValidator,
        TimeProvider timeProvider)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _createBookingValidator = createBookingValidator;
        _timeProvider = timeProvider;
    }


    public async Task<BookingResponseDto> CreateBookingAsync(
        CreateBookingRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidationResult validationResult = await _createBookingValidator.ValidateAsync(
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

        Room? room = await _roomRepository.GetByIdAsync(request.RoomId, cancellationToken);
        if (room is null)
        {
            throw new EntityNotFoundException(BookingErrorMessages.RoomNotFound);
        }

        if (room.Capacity <= 0)
        {
            throw new BookingValidationException(BookingErrorMessages.InvalidRoomCapacity);
        }

        DateTime officeStart = BookingTimeHelper.ToOfficeTime(request.StartTime, _timeProvider);
        DateTime officeEnd = BookingTimeHelper.ToOfficeTime(request.EndTime, _timeProvider);
        DateTime startTimeUtc = BookingTimeHelper.ToUtcFromOfficeTime(officeStart, _timeProvider);
        DateTime endTimeUtc = BookingTimeHelper.ToUtcFromOfficeTime(officeEnd, _timeProvider);

        bool hasOverlap = await _bookingRepository.HasOverlappingBookingAsync(
            room.Id,
            startTimeUtc,
            endTimeUtc,
            cancellationToken);

        if (hasOverlap)
        {
            throw new BookingConflictException(BookingErrorMessages.BookingOverlap);
        }

        Booking booking = new()
        {
            RoomId = room.Id,
            Title = request.Title.Trim(),
            BookedBy = request.BookedBy.Trim(),
            StartTime = startTimeUtc,
            EndTime = endTimeUtc,
            CreatedAt = _timeProvider.GetUtcNow().UtcDateTime
        };

        Booking createdBooking = await _bookingRepository.AddAsync(booking, cancellationToken);
        return createdBooking.ToResponseDto(_timeProvider, room.Name);
    }

    public async Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        Booking? booking = await _bookingRepository.GetByIdAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            throw new EntityNotFoundException(BookingErrorMessages.BookingNotFound);
        }

        await _bookingRepository.DeleteAsync(booking, cancellationToken);
    }
}
