using FestoolBookingSystem.Application.Rooms;
using System.ComponentModel.DataAnnotations;

namespace FestoolBookingSystem.Presentation.Rooms
{
    public record RoomSearchRequestQuery([Range(1, 100)] uint Limit = 20, uint Offset = 0)
    {
        public RoomSearchSpecification ToSearchSpecification() => new(Limit: Limit, Offset: Offset);
    }
}
