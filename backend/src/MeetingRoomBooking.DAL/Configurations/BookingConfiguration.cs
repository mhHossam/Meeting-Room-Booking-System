using MeetingRoomBooking.DAL.Constants;
using MeetingRoomBooking.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeetingRoomBooking.DAL.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(booking => booking.Id);

        builder.Property(booking => booking.RoomId)
            .IsRequired();

        builder.Property(booking => booking.Title)
            .IsRequired()
            .HasMaxLength(EntityConfigurationConstants.MaxBookingTitleLength);

        builder.Property(booking => booking.BookedBy)
            .IsRequired()
            .HasMaxLength(EntityConfigurationConstants.MaxBookedByLength);

        builder.Property(booking => booking.StartTime)
            .IsRequired();

        builder.Property(booking => booking.EndTime)
            .IsRequired();

        builder.Property(booking => booking.CreatedAt)
            .IsRequired();
    }
}
