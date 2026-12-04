using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public abstract class TripServiceTestBase
{
    protected static readonly DateTime Start = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

    protected Mock<ITripRepository> Trips { get; } = new();
    protected Mock<IPaymentClient> Payments { get; } = new();
    protected Mock<IClock> Clock { get; } = new();
    protected TripService Service { get; }

    protected TripServiceTestBase()
    {
        Service = new TripService(Trips.Object, Payments.Object, Clock.Object, new PriceCalculator());
    }

    protected Trip GivenTrip()
    {
        var trip = new Trip { Id = 1, BikeId = 7, CustomerId = 42, StartedAtUtc = Start };
        Trips.Setup(r => r.GetById(1)).Returns(trip);
        return trip;
    }

    protected void GivenNow(TimeSpan afterStart)
    {
        Clock.Setup(c => c.UtcNow).Returns(Start + afterStart);
    }
}
