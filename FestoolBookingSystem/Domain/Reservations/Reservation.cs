using FestoolBookingSystem.Common.Result;

namespace FestoolBookingSystem.Domain.Reservations
{
    public class Reservation
    {
        public ReservationId Id { get; private set; }
        public RoomId RoomId { get; private set; }
        public string Name { get; private set; }
        public string BookedFor { get; private set; }
        public DateTime StartsAt { get; private set; }
        public DateTime EndsAt { get; private set; }
        public ushort NumberOfAttendees { get; private set; }

        private Reservation() { } // Only for EF

        private Reservation(ReservationId id, RoomId roomId, string name, string bookedFor, DateTime startsAt, DateTime endsAt, ushort numberOfAttendees)
        {
            Id = id;
            RoomId = roomId;
            Name = name;
            BookedFor = bookedFor;
            StartsAt = startsAt;
            EndsAt = endsAt;
            NumberOfAttendees = numberOfAttendees;
        }

        public static Result<Reservation> Create(ReservationId id, Room room, string name, string bookedFor, DateTime startsAt, DateTime endsAt, ushort numberOfAttendees, IReservationRepository reservationRepository)
        {
            if (endsAt <= startsAt) return ReservationErrors.EndNotGreaterThanBeggining;

            if (numberOfAttendees > room.Capacity) return ReservationErrors.CapacityOverflow;

            if (reservationRepository.ExistsForRoom(room.Id, startsAt, endsAt)) return ReservationErrors.ReservationCollidatesWithAnother;

            return new Reservation(id, room.Id, name, bookedFor, startsAt, endsAt, numberOfAttendees);
        }
    }
}
