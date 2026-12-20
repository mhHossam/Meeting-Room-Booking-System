using MeetingRoomBooking.DAL.Constants;
using MeetingRoomBooking.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeetingRoomBooking.DAL.Configurations;

public sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms");

        builder.Property(room => room.Name)
            .IsRequired()
            .HasMaxLength(EntityConfigurationConstants.MaxRoomNameLength);

        builder.Property(room => room.Capacity)
            .IsRequired();

        builder.Property(room => room.Floor)
            .IsRequired();

        builder.HasMany(room => room.Bookings)
            .WithOne(booking => booking.Room)
            .HasForeignKey(booking => booking.RoomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
