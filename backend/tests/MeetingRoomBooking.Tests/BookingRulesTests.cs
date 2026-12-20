using FluentValidation.Results;
using MeetingRoomBooking.BLL.Constants;
using MeetingRoomBooking.BLL.DTOs.Requests;
using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.BLL.Exceptions;
using MeetingRoomBooking.BLL.Validators;
using MeetingRoomBooking.Tests.Infrastructure;
using Microsoft.Extensions.Time.Testing;

namespace MeetingRoomBooking.Tests;

public sealed class BookingRulesTests
{
    private static readonly DateOnly TestDate = new(2026, 12, 20);

    [Fact]
    public async Task ValidBooking_WithinRules_Succeeds()
    {
        await using SqliteTestContext context = await SqliteTestContext.CreateAsync();
        CreateBookingRequestDto request = CreateRequest(10, 0, 11, 0);

        ValidationResult validation = CreateValidator().Validate(request);
        BookingResponseDto created = await context.BookingService.CreateBookingAsync(request);

        Assert.True(validation.IsValid);
        Assert.True(created.Id > 0);
    }

    [Theory]
    [InlineData(10, 0, 12, 0)]   // Exact same slot
    [InlineData(9, 30, 10, 30)]  // Overlaps start
    [InlineData(11, 30, 12, 30)] // Overlaps end
    [InlineData(10, 30, 11, 30)] // Inside existing slot
    [InlineData(9, 30, 12, 30)]  // Wraps existing slot
    public async Task OverlappingBooking_InSameRoom_ThrowsConflict(
        int startHour,
        int startMinute,
        int endHour,
        int endMinute)
    {
        await using SqliteTestContext context = await SqliteTestContext.CreateAsync();
        await context.BookingService.CreateBookingAsync(CreateRequest(10, 0, 12, 0));

        BookingConflictException ex = await Assert.ThrowsAsync<BookingConflictException>(
            () => context.BookingService.CreateBookingAsync(
                CreateRequest(startHour, startMinute, endHour, endMinute)));

        Assert.Equal(BookingErrorMessages.BookingOverlap, ex.Message);
    }

    [Theory]
    [InlineData(9, 0, 10, 0)]  // Ends right when 10:00-12:00 starts
    [InlineData(12, 0, 13, 0)] // Starts right when 10:00-12:00 ends
    public async Task BackToBackBooking_InSameRoom_Succeeds(
        int startHour,
        int startMinute,
        int endHour,
        int endMinute)
    {
        await using SqliteTestContext context = await SqliteTestContext.CreateAsync();
        await context.BookingService.CreateBookingAsync(CreateRequest(10, 0, 12, 0));

        BookingResponseDto created = await context.BookingService.CreateBookingAsync(
            CreateRequest(startHour, startMinute, endHour, endMinute));

        Assert.True(created.Id > 0);
    }

    [Fact]
    public async Task SameTimeSlot_InDifferentRoom_Succeeds()
    {
        await using SqliteTestContext context = await SqliteTestContext.CreateAsync();
        await context.BookingService.CreateBookingAsync(CreateRequest(10, 0, 11, 0, roomId: 1));

        BookingResponseDto room2Booking = await context.BookingService.CreateBookingAsync(
            CreateRequest(10, 0, 11, 0, roomId: 2));

        Assert.Equal(2, room2Booking.RoomId);
    }

    [Theory]
    [InlineData(11, 0, 11, 0)] // End equals start
    [InlineData(12, 0, 11, 0)] // End before start
    public void InvalidTimeRange_FailsValidation(
        int startHour,
        int startMinute,
        int endHour,
        int endMinute)
    {
        ValidationResult result = CreateValidator()
            .Validate(CreateRequest(startHour, startMinute, endHour, endMinute));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == BookingErrorMessages.InvalidTimeRange);
    }

    [Fact]
    public void BookingInPast_FailsValidation()
    {
        ValidationResult result = CreateValidator(currentHour: 10)
            .Validate(CreateRequest(9, 30, 10, 30));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == BookingErrorMessages.BookingInPast);
    }

    [Theory]
    [InlineData(7, 30, 8, 30)]   // Starts before 08:00
    [InlineData(19, 30, 20, 30)] // Ends after 20:00
    public void OutsideWorkingHours_FailsValidation(
        int startHour,
        int startMinute,
        int endHour,
        int endMinute)
    {
        ValidationResult result = CreateValidator(currentHour: 7)
            .Validate(CreateRequest(startHour, startMinute, endHour, endMinute));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == BookingErrorMessages.OutsideWorkingHours);
    }

    [Fact]
    public void MaximumDurationExceeded_OverFourHours_FailsValidation()
    {
        ValidationResult result = CreateValidator()
            .Validate(CreateRequest(10, 0, 14, 30));

        Assert.False(result.IsValid);
        Assert.Contains(
            result.Errors,
            e => e.ErrorMessage == BookingErrorMessages.MaximumDurationExceeded);
    }

    private static CreateBookingRequestDto CreateRequest(
        int startHour,
        int startMinute,
        int endHour,
        int endMinute,
        int roomId = 1)
    {
        return new CreateBookingRequestDto(
            RoomId: roomId,
            Title: "Team Sync",
            BookedBy: "Mohamed Hossam",
            StartTime: TestDate.ToDateTime(new TimeOnly(startHour, startMinute)),
            EndTime: TestDate.ToDateTime(new TimeOnly(endHour, endMinute)));
    }

    private static CreateBookingRequestValidator CreateValidator(int currentHour = 9)
    {
        FakeTimeProvider timeProvider = new(
            new DateTimeOffset(2026, 12, 20, currentHour, 0, 0, TimeSpan.Zero));
        timeProvider.SetLocalTimeZone(TimeZoneInfo.Utc);

        return new CreateBookingRequestValidator(timeProvider);
    }

}
