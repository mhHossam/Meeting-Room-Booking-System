using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Requests;
using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.BLL.Exceptions;
using MeetingRoomBooking.BLL.Mapping;
using MeetingRoomBooking.DAL.Entities;
using MeetingRoomBooking.DAL.Interfaces;

namespace MeetingRoomBooking.BLL.Services.RoomService;

public sealed class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IBookingRepository _bookingRepository;

    public RoomService(
        IRoomRepository roomRepository,
        IBookingRepository bookingRepository)
    {
        _roomRepository = roomRepository;
        _bookingRepository = bookingRepository;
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

        DateTime rangeStart = request.Date.ToDateTime(TimeOnly.MinValue);
        DateTime rangeEnd = request.Date.AddDays(1).ToDateTime(TimeOnly.MinValue);

        IReadOnlyList<Booking> bookings = await _bookingRepository.GetByRoomAndDateRangeAsync(
            request.RoomId,
            rangeStart,
            rangeEnd,
            cancellationToken);

        return bookings
            .Select(booking => booking.ToResponseDto())
            .ToList();
    }

    public async Task<IReadOnlyList<RoomResponseDto>> GetAvailableRoomsAsync(
        GetAvailableRoomsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Room> availableRooms = await _roomRepository.GetAvailableRoomsAsync(
            request.MinCapacity,
            request.StartTime,
            request.EndTime,
            cancellationToken);

        return availableRooms
            .Select(room => room.ToResponseDto())
            .ToList();
    }
}
