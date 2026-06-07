namespace FestoolBookingSystem.Domain.Reservations
{
    public sealed record ReservationId(Guid Value)
    {
        public static implicit operator Guid(ReservationId reservationId) => reservationId.Value;
        public static explicit operator ReservationId(Guid id) => new(id);
    }
}
