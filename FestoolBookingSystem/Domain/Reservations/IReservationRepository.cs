namespace FestoolBookingSystem.Domain.Reservations
{
    public interface IReservationRepository
    {
        void Add(Reservation booking);
        Reservation? Find(ReservationId id);
        IReadOnlyList<Reservation> Search(ReservationSearchSpecification? specification = null);
        bool ExistsForRoom(RoomId roomId, DateTime from, DateTime to);
    }
}
