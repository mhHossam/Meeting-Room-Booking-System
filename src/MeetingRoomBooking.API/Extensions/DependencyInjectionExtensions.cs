using FluentValidation;
using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.Interfaces.Services;
using MeetingRoomBooking.BLL.Services;
using MeetingRoomBooking.DAL.Constants;
using MeetingRoomBooking.DAL.Data;
using MeetingRoomBooking.DAL.Interfaces;
using MeetingRoomBooking.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.API.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddApplicationDependencies(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        string? connectionString = configuration.GetConnectionString(
            EntityConfigurationConstants.DefaultConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{EntityConfigurationConstants.DefaultConnectionStringName}' is not configured.");
        }

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();

        services.AddSingleton(TimeProvider.System);
        services.AddValidatorsFromAssembly(typeof(BookingConstants).Assembly);

        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(
        this WebApplication app,
        CancellationToken cancellationToken = default)
    {
        using IServiceScope scope = app.Services.CreateScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        ILogger logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(DbInitializer));

        await DbInitializer.InitializeAsync(dbContext, logger, cancellationToken);
    }
}
