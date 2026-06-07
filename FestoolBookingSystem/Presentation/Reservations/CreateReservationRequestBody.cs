namespace FestoolBookingSystem.Presentation.Bookings
{
    public record CreateReservationRequestBody(
        Guid RoomId,
        string Name,
        string BookedFor,
        DateTime StartsAt,
        DateTime EndsAt,
        ushort NumberOfAttendees);
}
