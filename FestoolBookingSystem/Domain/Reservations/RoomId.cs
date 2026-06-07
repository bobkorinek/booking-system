namespace FestoolBookingSystem.Domain.Reservations
{
    public record RoomId(Guid Value)
    {
        public static implicit operator Guid(RoomId roomId) => roomId.Value;
        public static explicit operator RoomId(Guid id) => new(id);
    }
}
