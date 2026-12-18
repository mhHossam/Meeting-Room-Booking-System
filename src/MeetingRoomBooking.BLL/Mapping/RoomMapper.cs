using MeetingRoomBooking.BLL.DTOs.Responses;
using MeetingRoomBooking.DAL.Entities;

namespace MeetingRoomBooking.BLL.Mapping;

public static class RoomMapper
{
    public static RoomResponseDto ToResponseDto(this Room room)
    {
        ArgumentNullException.ThrowIfNull(room);

        return new RoomResponseDto(
            room.Id,
            room.Name,
            room.Capacity,
            room.Floor);
    }
}
