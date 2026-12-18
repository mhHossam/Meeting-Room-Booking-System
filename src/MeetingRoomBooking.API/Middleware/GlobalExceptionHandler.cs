using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.BLL.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace MeetingRoomBooking.API.Middleware;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        ErrorResponseDto errorResponse = MapException(httpContext, exception);

        httpContext.Response.StatusCode = errorResponse.StatusCode;
        httpContext.Response.ContentType = "application/json";

        await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);
        return true;
    }

    private ErrorResponseDto MapException(HttpContext httpContext, Exception exception)
    {
        switch (exception)
        {
            case BookingValidationException validationException:
                _logger.LogWarning(
                    "Validation failed for {Method} {Path}: {Message}",
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    validationException.Message);

                return new ErrorResponseDto(
                    StatusCodes.Status400BadRequest,
                    validationException.Message,
                    validationException.Errors);

            case EntityNotFoundException notFoundException:
                _logger.LogWarning(
                    "Resource not found for {Method} {Path}: {Message}",
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    notFoundException.Message);

                return new ErrorResponseDto(
                    StatusCodes.Status404NotFound,
                    notFoundException.Message);

            case BookingConflictException conflictException:
                _logger.LogWarning(
                    "Booking overlap conflict for {Method} {Path}: {Message}",
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    conflictException.Message);

                return new ErrorResponseDto(
                    StatusCodes.Status409Conflict,
                    conflictException.Message);

            default:
                _logger.LogError(
                    exception,
                    "Unhandled exception occurred while processing {Method} {Path}.",
                    httpContext.Request.Method,
                    httpContext.Request.Path);

                return new ErrorResponseDto(
                    StatusCodes.Status500InternalServerError,
                    BookingErrorMessages.UnexpectedServerError);
        }
    }
}
