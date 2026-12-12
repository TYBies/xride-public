namespace Xride.Domain.Booking;

public sealed class Trip
{
    private Trip() { }
    public Guid Id { get; private set; }
    public Guid PassengerId { get; private set; }
    public Guid QuoteId { get; private set; }
    public Guid? RequestedDriverId { get; private set; }
    public Guid? AssignedDriverId { get; private set; }
    public string Origin { get; private set; } = "";
    public string Destination { get; private set; } = "";
    public string Category { get; private set; } = "";
    public decimal QuotedAmount { get; private set; }
    public string Currency { get; private set; } = "GBP";
    public string PricingVersion { get; private set; } = "";
    public string PaymentChoice { get; private set; } = "";
    public string Status { get; private set; } = "Pending";
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    public FareRecord? Fare { get; private set; }
    public void CompleteFixture(DateTimeOffset now)
    {
        if (Status != "DestinationArrived" || Fare is not null || PricingVersion != "development-fixture-v1") throw new InvalidTripStageException();
        Status = "Completed"; UpdatedAt = now; Fare = FareRecord.Fixture(this, now);
    }
    public void Cancel(DateTimeOffset now)
    {
        if (Status is not ("Pending" or "Accepted" or "Arrived")) throw new InvalidTripStageException();
        Status = "Cancelled"; UpdatedAt = now;
    }
    public void ArriveDestination(DateTimeOffset now)
    {
        if (Status != "InProgress") throw new InvalidTripStageException();
        Status = "DestinationArrived"; UpdatedAt = now;
    }
    public void Start(DateTimeOffset now)
    {
        if (Status != "Arrived") throw new InvalidTripStageException();
        Status = "InProgress"; UpdatedAt = now;
    }
    public void Arrive(DateTimeOffset now)
    {
        if (Status != "Accepted") throw new InvalidTripStageException();
        Status = "Arrived"; UpdatedAt = now;
    }
    public void Accept(Guid driver, DateTimeOffset now)
    {
        if (Status != "Pending" || AssignedDriverId is not null) throw new InvalidTripStageException();
        AssignedDriverId = driver; Status = "Accepted"; UpdatedAt = now;
    }
    public static Trip Request(Quote quote, string paymentChoice, Guid? requestedDriverId, DateTimeOffset now)
    {
        if (paymentChoice is not ("through_xride" or "direct_to_driver")) throw new ArgumentException("Invalid payment choice.");
        return new()
        {
            Id = Guid.NewGuid(),
            PassengerId = quote.PassengerId,
            QuoteId = quote.Id,
            RequestedDriverId = requestedDriverId,
            Origin = quote.Origin,
            Destination = quote.Destination,
            Category = quote.Category,
            QuotedAmount = quote.Amount,
            Currency = quote.Currency,
            PricingVersion = quote.PricingVersion,
            PaymentChoice = paymentChoice,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
}
