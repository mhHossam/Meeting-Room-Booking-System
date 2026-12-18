using MeetingRoomBooking.DAL.Data;
using MeetingRoomBooking.DAL.Entities;
using MeetingRoomBooking.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.DAL.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _dbContext;

    public BookingRepository(AppDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Booking>> GetByRoomAndDateRangeAsync(
        int roomId,
        DateTime rangeStartUtc,
        DateTime rangeEndUtc,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bookings
            .AsNoTracking()
            .Include(booking => booking.Room)
            .Where(booking =>
                booking.RoomId == roomId &&
                booking.StartTime >= rangeStartUtc &&
                booking.StartTime < rangeEndUtc)
            .OrderBy(booking => booking.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<Booking?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bookings
            .FirstOrDefaultAsync(booking => booking.Id == id, cancellationToken);
    }

    public async Task<bool> HasOverlappingBookingAsync(
        int roomId,
        DateTime startTimeUtc,
        DateTime endTimeUtc,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bookings
            .AnyAsync(
                booking =>
                    booking.RoomId == roomId &&
                    booking.StartTime < endTimeUtc &&
                    booking.EndTime > startTimeUtc,
                cancellationToken);
    }

    public async Task<Booking> AddAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(booking);

        await _dbContext.Bookings.AddAsync(booking, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return booking;
    }

    public async Task DeleteAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(booking);

        _dbContext.Bookings.Remove(booking);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
