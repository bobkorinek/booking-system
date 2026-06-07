namespace FestoolBookingSystem.Presentation.Rooms
{
    public record CreateRoomRequestBody(
        string Name,
        ushort Capacity,
        string Building,
        short Floor,
        IReadOnlyList<string> Equipment);
}
