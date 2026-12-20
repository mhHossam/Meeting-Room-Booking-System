using MeetingRoomBooking.BLL.Services.BookingService;
using MeetingRoomBooking.DAL.Data;
using MeetingRoomBooking.DAL.Entities;
using MeetingRoomBooking.DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace MeetingRoomBooking.Tests.Infrastructure;

public sealed class SqliteTestContext : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    public AppDbContext DbContext { get; }

    public FakeTimeProvider TimeProvider { get; }

    public BookingService BookingService { get; }

    private SqliteTestContext(
        SqliteConnection connection,
        AppDbContext dbContext,
        FakeTimeProvider timeProvider)
    {
        _connection = connection;
        DbContext = dbContext;
        TimeProvider = timeProvider;

        RoomRepository roomRepository = new(dbContext);
        BookingRepository bookingRepository = new(dbContext);
        BookingService = new BookingService(bookingRepository, roomRepository, timeProvider);
    }

    public static async Task<SqliteTestContext> CreateAsync(
        DateTimeOffset? currentUtcTime = null)
    {
        SqliteConnection connection = new("DataSource=:memory:");
        await connection.OpenAsync();

        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        AppDbContext dbContext = new(options);
        await dbContext.Database.EnsureCreatedAsync();

        Room[] rooms =
        [
            new Room { Id = 1, Name = "Room A", Capacity = 6, Floor = 1 },
            new Room { Id = 2, Name = "Room B", Capacity = 10, Floor = 2 }
        ];

        await dbContext.Rooms.AddRangeAsync(rooms);
        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();

        FakeTimeProvider timeProvider = new(
            currentUtcTime ?? new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.Zero));
        timeProvider.SetLocalTimeZone(TimeZoneInfo.Utc);

        return new SqliteTestContext(connection, dbContext, timeProvider);
    }

    public async ValueTask DisposeAsync()
    {
        await DbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
