namespace MeetingRoomBooking.BLL.Mapping;

public static class BookingTimeHelper
{
    public static DateTime GetCurrentOfficeTime(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        DateTime utcNow = timeProvider.GetUtcNow().UtcDateTime;
        return TimeZoneInfo.ConvertTimeFromUtc(utcNow, timeProvider.LocalTimeZone);
    }

    public static DateTime ToOfficeTime(DateTime dateTime, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        return dateTime.Kind switch
        {
            DateTimeKind.Utc => DateTime.SpecifyKind(
                TimeZoneInfo.ConvertTimeFromUtc(dateTime, timeProvider.LocalTimeZone),
                DateTimeKind.Unspecified),
            DateTimeKind.Local => DateTime.SpecifyKind(
                TimeZoneInfo.ConvertTime(dateTime, TimeZoneInfo.Local, timeProvider.LocalTimeZone),
                DateTimeKind.Unspecified),
            _ => DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified)
        };
    }

    public static DateTime ToUtcFromOfficeTime(DateTime officeTime, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        TimeZoneInfo officeTimeZone = timeProvider.LocalTimeZone;
        DateTime unspecified = DateTime.SpecifyKind(officeTime, DateTimeKind.Unspecified);

        if (officeTimeZone.IsInvalidTime(unspecified))
        {
            return new DateTimeOffset(unspecified, officeTimeZone.BaseUtcOffset).UtcDateTime;
        }

        if (officeTimeZone.IsAmbiguousTime(unspecified))
        {
            TimeSpan[] offsets = officeTimeZone.GetAmbiguousTimeOffsets(unspecified);
            return new DateTimeOffset(unspecified, offsets[0]).UtcDateTime;
        }

        return TimeZoneInfo.ConvertTimeToUtc(unspecified, officeTimeZone);
    }

    public static DateTime ToOfficeTimeFromUtc(DateTime utcTime, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        DateTime normalizedUtc = utcTime.Kind == DateTimeKind.Utc
            ? utcTime
            : DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);

        return DateTime.SpecifyKind(
            TimeZoneInfo.ConvertTimeFromUtc(normalizedUtc, timeProvider.LocalTimeZone),
            DateTimeKind.Unspecified);
    }

    public static (DateTime RangeStartUtc, DateTime RangeEndUtc) GetOfficeDayUtcRange(
        DateOnly date,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        DateTime officeDayStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        DateTime officeNextDayStart = date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);

        return (
            ToUtcFromOfficeTime(officeDayStart, timeProvider),
            ToUtcFromOfficeTime(officeNextDayStart, timeProvider));
    }
}
