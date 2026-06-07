using FestoolBookingSystem.Application.Reservations;
using System.ComponentModel.DataAnnotations;

namespace FestoolBookingSystem.Presentation.Bookings
{
    public record ReservartionSearchRequestQuery([Range(1, 100)]uint Limit = 20, uint Offset = 0, DateOnly? Date = null)
    {
        public ReservationSearchSpecification ToSearchSpecification() => new(Date: Date, Limit: Limit, Offset: Offset);
    }
}