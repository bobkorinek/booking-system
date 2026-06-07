using FestoolBookingSystem.Application.Reservations;
using Microsoft.AspNetCore.Mvc;

namespace FestoolBookingSystem.Presentation.Bookings
{
    [ApiController]
    public class ReservationController(ReservationService reservationService) : ControllerBase
    {
        [HttpGet("/reservations")]
        public IEnumerable<ReservationResponseBody> Search([FromQuery]ReservartionSearchRequestQuery? query = null) =>
            reservationService
                .Search((query ?? new()).ToSearchSpecification())
                .Select(ReservationResponseBody.Create);

        [HttpGet("/reservations/{id}")]
        public ActionResult<ReservationResponseBody> Get(Guid id) => reservationService.Get(id) is { } res
                ? ReservationResponseBody.Create(res)
                : NotFound();

        [HttpGet("/rooms/{roomId}/reservations")]
        public IEnumerable<ReservationResponseBody> GetByRoom(Guid roomId) =>
            reservationService.Search(new(roomId)).Select(ReservationResponseBody.Create);

        [HttpPost("/reservations")]
        public ActionResult<CreateReservationResponseBody> Create([FromBody] CreateReservationRequestBody body)
        {
            var id = Guid.NewGuid();
            var result = reservationService.Create(new ReservationDto(
                id,
                body.RoomId,
                body.Name,
                body.BookedFor,
                body.StartsAt,
                body.EndsAt,
                body.NumberOfAttendees));

            if (result.IsFailure)
            {
                if (result.Error == ReservationErrors.RoomNotFound) return NotFound(result.Error.Code);

                return BadRequest(result.Error.Code);
            }

            var response = CreateReservationResponseBody.Create(id);
            return Created($"/reservations/{response.Id}", response);
        }
    }
}
