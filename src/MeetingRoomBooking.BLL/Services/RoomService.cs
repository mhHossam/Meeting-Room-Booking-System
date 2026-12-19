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
    private readonly TimeProvider _timeProvider;

    public RoomService(
        IRoomRepository roomRepository,
        IBookingRepository bookingRepository,
        TimeProvider timeProvider)
    {
        _roomRepository = roomRepository;
        _bookingRepository = bookingRepository;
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
        bool roomExists = await _roomRepository.ExistsAsync(request.RoomId, cancellationToken);

        if (!roomExists)
            throw new EntityNotFoundException(BookingErrorMessages.RoomNotFound);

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

    public async Task<IReadOnlyList<RoomResponseDto>> GetAvailableRoomsAsync(
        GetAvailableRoomsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        DateTime officeStart = BookingTimeHelper.ToOfficeTime(request.StartTime, _timeProvider);
        DateTime officeEnd = BookingTimeHelper.ToOfficeTime(request.EndTime, _timeProvider);
        DateTime startTimeUtc = BookingTimeHelper.ToUtcFromOfficeTime(officeStart, _timeProvider);
        DateTime endTimeUtc = BookingTimeHelper.ToUtcFromOfficeTime(officeEnd, _timeProvider);

        IReadOnlyList<Room> availableRooms = await _roomRepository.GetAvailableRoomsAsync(
            request.MinCapacity,
            startTimeUtc,
            endTimeUtc,
            cancellationToken);

        return availableRooms
            .Select(room => room.ToResponseDto())
            .ToList();
    }
}
