using Xride.Domain.Booking;

namespace Xride.UnitTests;

public sealed class TripTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 23, 10, 0, 0, TimeSpan.Zero);
    private static readonly Guid DriverId = Guid.NewGuid();
    private static Trip At(string state)
    {
        var trip = Trip.Request(Quote.Fixture(Guid.NewGuid(), "A", "B", "standard", Now), "direct_to_driver", null, Now);
        if (state == "Cancelled") { trip.Cancel(Now); return trip; }
        if (state == "Pending") return trip;
        trip.Accept(DriverId, Now); if (state == "Accepted") return trip;
        trip.Arrive(Now); if (state == "Arrived") return trip;
        trip.Start(Now); if (state == "InProgress") return trip;
        trip.ArriveDestination(Now); if (state == "DestinationArrived") return trip;
        trip.CompleteFixture(Now); return trip;
    }
    public static IEnumerable<object[]> Transitions()
    {
        foreach (var state in new[] { "Pending", "Accepted", "Arrived", "InProgress", "DestinationArrived", "Completed", "Cancelled" })
            foreach (var command in new[] { "accept", "arrive", "start", "arrive-destination", "complete", "cancel" })
            {
                var next = (state, command) switch
                {
                    ("Pending", "accept") => "Accepted",
                    ("Accepted", "arrive") => "Arrived",
                    ("Arrived", "start") => "InProgress",
                    ("InProgress", "arrive-destination") => "DestinationArrived",
                    ("DestinationArrived", "complete") => "Completed",
                    ("Pending" or "Accepted" or "Arrived", "cancel") => "Cancelled",
                    _ => null
                };
                yield return [state, command, next!];
            }
    }
    [Theory, MemberData(nameof(Transitions))]
    public void Lifecycle_AllAllowedAndForbiddenTransitions(string state, string command, string? next)
    {
        var trip = At(state); var at = Now.AddMinutes(1);
        var originalFare = trip.Fare; var originalTime = trip.UpdatedAt;
        void Execute()
        {
            switch (command)
            {
                case "accept": trip.Accept(DriverId, at); break;
                case "arrive": trip.Arrive(at); break;
                case "start": trip.Start(at); break;
                case "arrive-destination": trip.ArriveDestination(at); break;
                case "complete": trip.CompleteFixture(at); break;
                case "cancel": trip.Cancel(at); break;
            }
        }
        if (next is null)
        {
            Assert.Throws<InvalidTripStageException>(Execute); Assert.Equal(state, trip.Status);
            Assert.Same(originalFare, trip.Fare); Assert.Equal(originalTime, trip.UpdatedAt); return;
        }
        Execute(); Assert.Equal(next, trip.Status); Assert.Equal(at, trip.UpdatedAt);
        Assert.Equal("direct_to_driver", trip.PaymentChoice); Assert.Equal(12.50m, trip.QuotedAmount);
        Assert.Equal("GBP", trip.Currency);
        if (next == "Completed") { Assert.NotNull(trip.Fare); Assert.Equal(12.50m, trip.Fare.RecordedAmount); Assert.Equal(at, trip.Fare.RecordedAt); }
        else Assert.Null(trip.Fare);
    }
    [Fact]
    public void DestinationArrival_IsRequiredBeforeCompletion_AndDoesNotRecordFare()
    {
        var trip = At("InProgress");
        Assert.Throws<InvalidTripStageException>(() => trip.CompleteFixture(Now));
        trip.ArriveDestination(Now.AddMinutes(1));
        Assert.Equal("DestinationArrived", trip.Status);
        Assert.Null(trip.Fare);
        trip.CompleteFixture(Now.AddMinutes(2));
        Assert.Equal("Completed", trip.Status);
        Assert.NotNull(trip.Fare);
    }

    [Theory]
    [InlineData("paid")]
    [InlineData("cash")]
    [InlineData("")]
    public void PaymentChoice_DoesNotInventMethodsOrCollection(string value)
        => Assert.Throws<ArgumentException>(() => Trip.Request(Quote.Fixture(Guid.NewGuid(), "A", "B", "standard", Now), value, null, Now));

    [Fact]
    public void FixtureEligibility_ExpiresAndHonorsPreferredDriverWithoutMembership()
    {
        var driver = Driver.Fixture(DriverId, Now);
        var quote = Quote.Fixture(Guid.NewGuid(), "A", "B", "standard", Now);
        Assert.True(driver.CanAccept(Trip.Request(quote, "through_xride", DriverId, Now), Now));
        Assert.False(driver.CanAccept(Trip.Request(quote, "through_xride", Guid.NewGuid(), Now), Now));
        Assert.False(driver.CanAccept(Trip.Request(quote, "through_xride", null, Now), Now.AddDays(1)));
        Assert.DoesNotContain(typeof(Trip).Assembly.GetReferencedAssemblies(), x => x.Name!.StartsWith("Microsoft.EntityFrameworkCore") || x.Name.StartsWith("Microsoft.AspNetCore"));
    }
}
