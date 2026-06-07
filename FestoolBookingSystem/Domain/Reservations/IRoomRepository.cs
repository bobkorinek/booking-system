using System.Collections.Generic;

namespace FestoolBookingSystem.Domain.Reservations
{
    public interface IRoomRepository
    {
        void Add(Room room);
        Room? Find(RoomId id);
        IReadOnlyList<Room> Search(RoomSearchSpecification? specification = null);
    }
}
