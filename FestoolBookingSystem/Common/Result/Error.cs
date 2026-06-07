namespace FestoolBookingSystem.Common.Result
{
    public readonly record struct Error(string Code)
    {
        public static readonly Error None = new(string.Empty);
    }
}
