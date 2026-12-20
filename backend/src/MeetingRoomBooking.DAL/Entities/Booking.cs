namespace MeetingRoomBooking.DAL.Entities;

public sealed class Booking
{
    public int Id { get; set; }

    public int RoomId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string BookedBy { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public DateTime CreatedAt { get; set; }

    public Room Room { get; set; } = null!;
}
