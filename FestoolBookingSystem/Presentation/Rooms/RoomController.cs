using FestoolBookingSystem.Application.Rooms;
using Microsoft.AspNetCore.Mvc;

namespace FestoolBookingSystem.Presentation.Rooms
{
    [ApiController]
    public class RoomController(RoomService roomApplicationService) : ControllerBase
    {
        [HttpGet("/rooms")]
        public IEnumerable<RoomResponseBody> Search([FromQuery] RoomSearchRequestQuery? query = null) =>
            roomApplicationService
                .Search((query ?? new()).ToSearchSpecification())
                .Select(RoomResponseBody.Create);

        [HttpGet("/rooms/{id}")]
        public ActionResult<RoomResponseBody> Get(Guid id) => roomApplicationService.Find(id) is { } room
            ? RoomResponseBody.Create(room)
            : NotFound();

        [HttpPost("/rooms")]
        public ActionResult<CreateRoomResponseBody> Create([FromBody] CreateRoomRequestBody body)
        {
            var id = Guid.NewGuid();
            var result = roomApplicationService.Create(new RoomDto(
                id,
                body.Name,
                body.Capacity,
                body.Building,
                body.Floor,
                body.Equipment));

            if (result.IsFailure) return BadRequest(result.Error.Code);

            return Created($"/rooms/{id}", new CreateRoomResponseBody(id));
        }
    }
}
