using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Requests;
using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.BLL.Exceptions;
using MeetingRoomBooking.BLL.Mapping;
using MeetingRoomBooking.DAL.Entities;
using MeetingRoomBooking.DAL.Interfaces;

namespace MeetingRoomBooking.BLL.Services.BookingService;

public sealed class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly TimeProvider _timeProvider;

    public BookingService(
        IBookingRepository bookingRepository,
        IRoomRepository roomRepository,
        TimeProvider timeProvider)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _timeProvider = timeProvider;
    }

    public async Task<BookingResponseDto> CreateBookingAsync(
        CreateBookingRequestDto request,
        CancellationToken cancellationToken = default)
    {
        Room? room = await _roomRepository.GetByIdAsync(request.RoomId, cancellationToken);

        if (room is null)
            throw new EntityNotFoundException(BookingErrorMessages.RoomNotFound);

        if (room.Capacity <= 0)
            throw new BookingValidationException(BookingErrorMessages.InvalidRoomCapacity);

        bool hasOverlap = await _bookingRepository.HasOverlappingBookingAsync(
            room.Id,
            request.StartTime,
            request.EndTime,
            cancellationToken);

        if (hasOverlap)
            throw new BookingConflictException(BookingErrorMessages.BookingOverlap);

        Booking booking = new()
        {
            RoomId = room.Id,
            Title = request.Title.Trim(),
            BookedBy = request.BookedBy.Trim(),
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            CreatedAt = _timeProvider.GetUtcNow().UtcDateTime
        };

        Booking createdBooking = await _bookingRepository.AddAsync(booking, cancellationToken);
        return createdBooking.ToResponseDto(room.Name);
    }

    public async Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        Booking? booking = await _bookingRepository.GetByIdAsync(bookingId, cancellationToken);

        if (booking is null)
            throw new EntityNotFoundException(BookingErrorMessages.BookingNotFound);

        await _bookingRepository.DeleteAsync(booking, cancellationToken);
    }
}
