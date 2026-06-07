using DomainRoomSearchSpecification = FestoolBookingSystem.Domain.Reservations.RoomSearchSpecification;

namespace FestoolBookingSystem.Application.Rooms
{
    public record RoomSearchSpecification(uint? Limit = null, uint? Offset = null)
    {
        public DomainRoomSearchSpecification ToDomainSearchSpecification() => new(Limit, Offset);
    }
}
