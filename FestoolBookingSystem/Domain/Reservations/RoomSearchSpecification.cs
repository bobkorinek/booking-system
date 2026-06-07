namespace FestoolBookingSystem.Domain.Reservations
{
    public record RoomSearchSpecification(uint? Limit = null, uint? Offset = null);
}
