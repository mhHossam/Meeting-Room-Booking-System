using MeetingRoomBooking.DAL.Entities;

namespace MeetingRoomBooking.DAL.Interfaces;

public interface IBookingRepository
{
    Task<IReadOnlyList<Booking>> GetByRoomAndDateRangeAsync(
        int roomId,
        DateTime rangeStart,
        DateTime rangeEnd,
        CancellationToken cancellationToken = default);

    Task<Booking?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> HasOverlappingBookingAsync(
        int roomId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    Task<Booking> AddAsync(Booking booking, CancellationToken cancellationToken = default);

    Task DeleteAsync(Booking booking, CancellationToken cancellationToken = default);
}
