using MeetingRoomBooking.DAL.Data;
using MeetingRoomBooking.DAL.Entities;
using MeetingRoomBooking.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.DAL.Repositories;

public sealed class RoomRepository : IRoomRepository
{
    private readonly AppDbContext _dbContext;

    public RoomRepository(AppDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Rooms
            .AsNoTracking()
            .OrderBy(room => room.Floor)
            .ThenBy(room => room.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(room => room.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Rooms
            .AnyAsync(room => room.Id == id, cancellationToken);
    }
}
