namespace FestoolBookingSystem.Domain.Reservations
{
    public record RoomLocation
    {
        private RoomLocation() { }

        public RoomLocation(string building, short floor)
        {
            Building = building;
            Floor = floor;
        }

        public string Building { get; }
        public short Floor { get; }
    }
}
