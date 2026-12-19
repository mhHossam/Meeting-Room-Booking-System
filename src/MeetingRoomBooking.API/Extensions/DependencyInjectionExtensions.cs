using FluentValidation;
using MeetingRoomBooking.API.Constants;
using MeetingRoomBooking.API.Middleware;
using MeetingRoomBooking.API.Options;
using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.BLL.Interfaces.Services;
using MeetingRoomBooking.BLL.Services;
using MeetingRoomBooking.DAL.Constants;
using MeetingRoomBooking.DAL.Data;
using MeetingRoomBooking.DAL.Interfaces;
using MeetingRoomBooking.DAL.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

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
            throw new InvalidOperationException(
                $"Connection string '{EntityConfigurationConstants.DefaultConnectionStringName}' is not configured.");
        

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();

        services.AddSingleton(TimeProvider.System);

        services
            .AddFluentValidationAutoValidation()
            .AddValidatorsFromAssembly(typeof(BookingConstants).Assembly);

        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IBookingService, BookingService>();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                List<string> errors = context.ModelState.Values
                    .SelectMany(entry => entry.Errors)
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? BookingErrorMessages.ValidationFailed
                        : error.ErrorMessage)
                    .Distinct()
                    .ToList();

                string message = errors.Count == 1
                    ? errors[0]
                    : BookingErrorMessages.ValidationFailed;

                ErrorResponseDto response = new(
                    StatusCodes.Status400BadRequest,
                    message,
                    errors);

                return new BadRequestObjectResult(response);
            };
        });

        CorsOptions corsOptions = configuration
            .GetSection(CorsOptions.SectionName)
            .Get<CorsOptions>() ?? new CorsOptions();

        services.Configure<CorsOptions>(configuration.GetSection(CorsOptions.SectionName));

        services.AddCors(options =>
        {
            options.AddPolicy(ApiConstants.AllowAngularClientPolicy, policy =>
            {
                if (corsOptions.AllowedOrigins.Length > 0)
                {
                    policy.WithOrigins(corsOptions.AllowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                }
            });
        });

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
