using FluentValidation;
using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.DAL.Constants;
using MeetingRoomBooking.DAL.Data;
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
        services.AddSingleton(TimeProvider.System);
        services.AddValidatorsFromAssembly(typeof(BookingConstants).Assembly);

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
