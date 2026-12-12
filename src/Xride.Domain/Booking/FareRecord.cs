namespace Xride.Domain.Booking;

public sealed class FareRecord
{
    private FareRecord() { }
    public Guid Id { get; private set; }
    public Guid TripId { get; private set; }
    public Guid DriverId { get; private set; }
    public decimal RecordedAmount { get; private set; }
    public string Currency { get; private set; } = "GBP";
    public DateTimeOffset RecordedAt { get; private set; }
    internal static FareRecord Fixture(Trip trip, DateTimeOffset now) => new()
    {
        Id = Guid.NewGuid(),
        TripId = trip.Id,
        DriverId = trip.AssignedDriverId!.Value,
        RecordedAmount = trip.QuotedAmount,
        Currency = trip.Currency,
        RecordedAt = now
    };
}
