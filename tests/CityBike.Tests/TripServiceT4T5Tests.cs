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
}
