using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceT4T5Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_PaymentSucceeds_ReturnsCompleted()
    {
        Trip trip = GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));

        Payments
            .Setup(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()))
            .Returns(true);

        EndTripResult result = Service.EndTrip(trip.Id);

        Assert.Equal(EndTripResult.Completed, result);
    }

    [Fact]
    public void EndTrip_PaymentSucceeds_SavesEndTimeAndPrice()
    {
        Trip trip = GivenTrip();
        TimeSpan duration = TimeSpan.FromMinutes(18);
        DateTime expectedEnd = Start + duration;
        decimal expectedPrice = 55m;
        GivenNow(duration);

        Payments
            .Setup(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()))
            .Returns(true);

        Service.EndTrip(trip.Id);

        Trips.Verify(r => r.Save(It.Is<Trip>(t =>
            t.Id == trip.Id
            && t.EndedAtUtc == expectedEnd
            && t.Price == expectedPrice)));
    }

    [Fact]
    public void EndTrip_PaymentSucceeds_SavesAndChargesExactlyOnce()
    {
        Trip trip = GivenTrip();
        decimal expectedPrice = 55m;
        GivenNow(TimeSpan.FromMinutes(18));

        Payments
            .Setup(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()))
            .Returns(true);

        Service.EndTrip(trip.Id);

        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Once());
        Payments.Verify(p => p.Charge(trip.CustomerId, expectedPrice), Times.Once());
        Payments.VerifyNoOtherCalls();
    }
}
