using FestoolBookingSystem.Common.Result;
using FestoolBookingSystem.Domain.Reservations;
using DomainRoomSearchSpecification = FestoolBookingSystem.Domain.Reservations.RoomSearchSpecification;

namespace FestoolBookingSystem.Application.Rooms
{
    public class RoomService(IRoomRepository roomRepository)
    {
        public RoomDto? Find(Guid id) => roomRepository.Find(new(id)) is { } room
                ? RoomDto.CreateFrom(room)
                : null;

        public IReadOnlyList<RoomDto> Search(RoomSearchSpecification? specification = null) => roomRepository
                .Search(specification?.ToDomainSearchSpecification())
                .Select(RoomDto.CreateFrom).ToArray();

        public Result Create(RoomDto room)
        {
            var entity = new Room(
                new(room.Id),
                room.Name,
                room.Capacity,
                new RoomLocation(room.Building, room.Floor),
                room.Equipment.Select(name => new Equipment(name)).ToList());

            roomRepository.Add(entity);
            return Result.Success();
        }
    }
}
