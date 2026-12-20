using MeetingRoomBooking.DAL.Entities;

namespace MeetingRoomBooking.DAL.Interfaces;

public interface IRoomRepository
{
    Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(
        int minCapacity,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);
}
