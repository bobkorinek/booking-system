using FestoolBookingSystem.Domain.Reservations;

namespace FestoolBookingSystem.Application.Rooms
{
    public record RoomDto(
        Guid Id,
        string Name,
        ushort Capacity,
        string Building,
        short Floor,
        IReadOnlyList<string> Equipment)
    {
        public static RoomDto CreateFrom(Room room)
            => new(
                room.Id,
                room.Name,
                room.Capacity,
                room.Location.Building,
                room.Location.Floor,
                room.Equipment.Select(item => item.Name).ToArray());
    }
}
