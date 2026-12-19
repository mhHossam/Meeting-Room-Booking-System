using System.Linq.Expressions;
using MeetingRoomBooking.DAL.Entities;

namespace MeetingRoomBooking.DAL.Repositories;

public static class BookingOverlapExpressions
{
    public static Expression<Func<Booking, bool>> OverlapsSlot(
        DateTime startTimeUtc,
        DateTime endTimeUtc)
    {
        return booking =>
            booking.StartTime < endTimeUtc &&
            booking.EndTime > startTimeUtc;
    }
}
