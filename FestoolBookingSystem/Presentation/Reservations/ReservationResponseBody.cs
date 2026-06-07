using FestoolBookingSystem.Application.Reservations;

namespace FestoolBookingSystem.Presentation.Bookings
{
    public record ReservationResponseBody(Guid Id, Guid RoomId, string Name, string BookedFor, DateTime StartsAt, DateTime EndsAt, ushort NumberOfAttendees)
    {
        public static ReservationResponseBody Create(ReservationDto reservation)
            => new(reservation.Id, reservation.RoomId, reservation.Name, reservation.BookedFor, reservation.StartsAt, reservation.EndsAt, reservation.NumberOfAttendees);
    }
}
