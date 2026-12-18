using MeetingRoomBooking.DAL.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MeetingRoomBooking.DAL.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        AppDbContext dbContext,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentNullException.ThrowIfNull(logger);

        EnsureSqliteDirectoryExists(dbContext.Database.GetConnectionString());

        if (dbContext.Database.GetMigrations().Any())
        {
            await dbContext.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            await dbContext.Database.EnsureCreatedAsync(cancellationToken);
        }

        await SeedRoomsAsync(dbContext, logger, cancellationToken);
    }

    private static void EnsureSqliteDirectoryExists(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        SqliteConnectionStringBuilder builder = new(connectionString);
        if (string.IsNullOrWhiteSpace(builder.DataSource) ||
            string.Equals(builder.DataSource, ":memory:", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        string? directory = Path.GetDirectoryName(Path.GetFullPath(builder.DataSource));
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    private static async Task SeedRoomsAsync(
        AppDbContext dbContext,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        if (await dbContext.Rooms.AnyAsync(cancellationToken))
        {
            return;
        }

        Room[] seedRooms =
        [
            new Room { Name = "Sinai Focus Pod", Capacity = 4, Floor = 1 },
            new Room { Name = "Nile Collaboration Room", Capacity = 8, Floor = 2 },
            new Room { Name = "Delta Innovation Lab", Capacity = 10, Floor = 2 },
            new Room { Name = "Cairo Executive Suite", Capacity = 6, Floor = 3 },
            new Room { Name = "Atlas Boardroom", Capacity = 14, Floor = 3 }
        ];

        await dbContext.Rooms.AddRangeAsync(seedRooms, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded {RoomCount} default meeting rooms into the database.", seedRooms.Length);
    }
}
