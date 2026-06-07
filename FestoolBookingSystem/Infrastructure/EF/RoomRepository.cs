using FestoolBookingSystem.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace FestoolBookingSystem.Infrastructure.EF
{
    internal sealed class RoomRepository(BookingDbContext db) : IRoomRepository
    {
        public void Add(Room room)
        {
            db.Rooms.Add(room);
            db.SaveChanges();
        }

        public Room? Find(RoomId id)
        {
            return db.Rooms
                .Include(room => room.Equipment)
                .SingleOrDefault(room => room.Id == id);
        }

        public IReadOnlyList<Room> Search(RoomSearchSpecification? specification = null)
        {
            IQueryable<Room> rooms = db.Rooms
                .Include(room => room.Equipment)
                .OrderBy(room => room.Location.Building)
                .ThenBy(room => room.Location.Floor)
                .ThenBy(room => room.Name)
                .ThenBy(room => room.Id);

            if (specification?.Offset is uint offset)
            {
                rooms = rooms.Skip((int)offset);
            }

            if (specification?.Limit is uint limit)
            {
                rooms = rooms.Take((int)limit);
            }

            return rooms.ToArray();
        }
    }
}
