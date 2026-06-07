using DomainReservationSearchSpecification = FestoolBookingSystem.Domain.Reservations.ReservationSearchSpecification;

namespace FestoolBookingSystem.Application.Reservations
{
    public record ReservationSearchSpecification(Guid? RoomId = null, DateOnly? Date = null, uint? Limit = null, uint? Offset = null)
    {
        public DomainReservationSearchSpecification ToDomainSearchSpecification() => new DomainReservationSearchSpecification(RoomId, Date, Limit, Offset);
    }
}
