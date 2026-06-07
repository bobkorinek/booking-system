namespace FestoolBookingSystem.Domain.Reservations
{
    public record ReservationSearchSpecification(Guid? RoomId = null, DateOnly? Date = null, uint? Limit = null, uint? Offset = null);
}
