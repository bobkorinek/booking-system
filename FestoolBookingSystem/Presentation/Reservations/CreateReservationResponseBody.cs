namespace FestoolBookingSystem.Presentation.Bookings
{
    public record CreateReservationResponseBody(Guid Id)
    {
        public static CreateReservationResponseBody Create(Guid id) => new(id);
    }
}
