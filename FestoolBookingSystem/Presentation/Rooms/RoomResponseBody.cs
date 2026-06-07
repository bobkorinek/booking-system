using FestoolBookingSystem.Application.Rooms;

namespace FestoolBookingSystem.Presentation.Rooms
{
    public record RoomResponseBody(Guid Id, string Name, ushort Capacity, string Building, short Floor, IReadOnlyList<string> Equipment)
    {
        public static RoomResponseBody Create(RoomDto room)
            => new(room.Id, room.Name, room.Capacity, room.Building, room.Floor, room.Equipment);
    }
}
