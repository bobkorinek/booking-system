namespace FestoolBookingSystem.Domain.Reservations
{
    public class Room
    {
        public RoomId Id { get; private set; }
        public string Name { get; private set; }
        public ushort Capacity { get; private set; }
        public RoomLocation Location { get; private set; }
        public List<Equipment> Equipment { get; private set; }

        private Room() { } // Only for EF

        public Room(RoomId id, string name, ushort capacity, RoomLocation location, List<Equipment> equipment)
        {
            Id = id;
            Name = name;
            Capacity = capacity;
            Location = location;
            Equipment = equipment;
        }
    }
}
