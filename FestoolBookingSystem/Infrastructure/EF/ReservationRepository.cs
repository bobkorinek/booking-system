using FestoolBookingSystem.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace FestoolBookingSystem.Infrastructure.EF
{
    internal sealed class ReservationRepository(BookingDbContext db) : IReservationRepository
    {
        public void Add(Reservation booking)
        {
            db.Reservations.Add(booking);
            db.SaveChanges();
        }

        public Reservation? Find(ReservationId id) => db.Reservations
                .SingleOrDefault(reservation => reservation.Id == id);

        public IReadOnlyList<Reservation> Search(ReservationSearchSpecification? specification = null)
        {
            IQueryable<Reservation> reservations = db.Reservations
                .OrderBy(reservation => reservation.StartsAt)
                .ThenBy(reservation => reservation.Id);

            if (specification?.RoomId is Guid roomId)
            {
                RoomId domainRoomId = new(roomId);
                reservations = reservations.Where(reservation => reservation.RoomId == domainRoomId);
            }

            if (specification?.Date is DateOnly date)
            {
                var from = date.ToDateTime(TimeOnly.MinValue);
                var to = date.AddDays(1).ToDateTime(TimeOnly.MinValue);
                reservations = reservations.Where(reservation => reservation.StartsAt < to && reservation.EndsAt > from);
            }

            if (specification?.Offset is uint offset)
            {
                reservations = reservations.Skip((int)offset);
            }

            if (specification?.Limit is uint limit)
            {
                reservations = reservations.Take((int)limit);
            }

            return reservations.ToArray();
        }

        public bool ExistsForRoom(RoomId roomId, DateTime from, DateTime to) => db.Reservations
                .Any(reservation => reservation.RoomId == (RoomId)roomId && reservation.StartsAt < to && reservation.EndsAt > from);
    }
}
