namespace Xride.Domain.Booking;

// Explicit development eligibility snapshot; not a production document checklist.
public sealed class Driver
{
    private Driver() { }
    public Guid Id { get; private set; }
    public bool Approved { get; private set; }
    public bool DocumentsReviewed { get; private set; }
    public bool IsOnline { get; private set; }
    public DateTimeOffset DocumentsExpireAt { get; private set; }
    public string Category { get; private set; } = "standard";
    public string Source { get; private set; } = "development-fixture-v1";
    public long EligibilityVersion { get; private set; } = 1;
    public byte[] RowVersion { get; private set; } = [];
    public static Driver Fixture(Guid account, DateTimeOffset now) => new()
    {
        Id = account,
        Approved = true,
        DocumentsReviewed = true,
        IsOnline = true,
        DocumentsExpireAt = now.AddDays(1)
    };
    public bool CanAccept(Trip trip, DateTimeOffset now) => Approved && DocumentsReviewed && IsOnline &&
        DocumentsExpireAt > now && Category == trip.Category && (trip.RequestedDriverId is null || trip.RequestedDriverId == Id);
}
public sealed class InvalidTripStageException() : Exception("Invalid trip transition.");
