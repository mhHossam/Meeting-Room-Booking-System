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
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Booking>> GetByRoomAndDateRangeAsync(
        int roomId,
        DateTime rangeStart,
        DateTime rangeEnd,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bookings
            .AsNoTracking()
            .Include(booking => booking.Room)
            .Where(booking =>
                booking.RoomId == roomId &&
                booking.StartTime >= rangeStart &&
                booking.StartTime < rangeEnd)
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
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bookings
            .AnyAsync(
                booking =>
                    booking.RoomId == roomId &&
                    booking.StartTime < endTime &&
                    booking.EndTime > startTime,
                cancellationToken);
    }

    public async Task<Booking> AddAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        await _dbContext.Bookings.AddAsync(booking, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return booking;
    }

    public async Task DeleteAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        _dbContext.Bookings.Remove(booking);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
