using FestoolBookingSystem.Domain.Reservations;

namespace FestoolBookingSystem.Application.Reservations
{
    public record ReservationDto(Guid Id, Guid RoomId, string Name, string BookedFor, DateTime StartsAt, DateTime EndsAt, ushort NumberOfAttendees)
    {
        public static ReservationDto CreateFrom(Reservation reservation)
            => new(reservation.Id, reservation.RoomId, reservation.Name, reservation.BookedFor, reservation.StartsAt, reservation.EndsAt, reservation.NumberOfAttendees);
    }
}
