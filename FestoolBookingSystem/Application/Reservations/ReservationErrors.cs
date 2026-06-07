using FestoolBookingSystem.Common.Result;

namespace FestoolBookingSystem.Application.Reservations
{
    public static class ReservationErrors
    {
        public static readonly Error EndNotGreaterThanBeggining = new("Reservations.EndNotGreaterThanBeggining");
        public static readonly Error ReservationCollidatesWithAnother = new("Reservations.ReservationCollidatesWithAnother");
        public static readonly Error CapacityOverflow = new("Reservations.CapacityOverflow");
        public static readonly Error RoomNotFound = new("Reservations.RoomNotFound");
    }
}
