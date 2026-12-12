namespace Xride.Domain.Booking;

public sealed class Quote
{
    private Quote() { }
    public Guid Id { get; private set; }
    public Guid PassengerId { get; private set; }
    public string Origin { get; private set; } = "";
    public string Destination { get; private set; } = "";
    public string Category { get; private set; } = "";
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "GBP";
    public string PricingVersion { get; private set; } = "development-fixture-v1";
    public DateTimeOffset ExpiresAt { get; private set; }
    public static Quote Fixture(Guid passenger, string origin, string destination, string category, DateTimeOffset now)
        => new()
        {
            Id = Guid.NewGuid(),
            PassengerId = passenger,
            Origin = origin,
            Destination = destination,
            Category = category,
            Amount = 12.50m,
            ExpiresAt = now.AddMinutes(5)
        };
}
