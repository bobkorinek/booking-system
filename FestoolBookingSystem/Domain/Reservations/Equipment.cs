namespace FestoolBookingSystem.Domain.Reservations
{
    public class Equipment
    {
        private Equipment()
        {
        }

        public Equipment(string name)
        {
            Name = name;
        }

        public string Name { get; private set; } = string.Empty;

        public override string? ToString() => Name;
    }
}
