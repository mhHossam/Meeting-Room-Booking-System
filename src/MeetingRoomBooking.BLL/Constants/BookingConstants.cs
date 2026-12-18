using MeetingRoomBooking.DAL.Constants;

namespace MeetingRoomBooking.BLL.Constants;

public static class BookingConstants
{
    public const int MaximumDurationHours = 4;
    public const int MaxRoomNameLength = EntityConfigurationConstants.MaxRoomNameLength;
    public const int MaxBookingTitleLength = EntityConfigurationConstants.MaxBookingTitleLength;
    public const int MaxBookedByLength = EntityConfigurationConstants.MaxBookedByLength;
}
