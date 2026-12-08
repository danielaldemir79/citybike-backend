using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT6Tests : TripServiceTestBase
{
  [Fact]
  public void EndTrip_EndTimeBeforeStartTime_ReturnsInvalidTrip()
  {
    GivenTrip();
    GivenNow(TimeSpan.FromMinutes(-5));

    EndTripResult result = Service.EndTrip(1);

    Assert.Equal(EndTripResult.InvalidTrip, result);
  }

  [Fact]
  public void EndTrip_EndTimeBeforeStartTime_DoesNotChangeOrSaveTrip()
  {
    Trip trip = GivenTrip();
    GivenNow(TimeSpan.FromMinutes(-5));

    Service.EndTrip(1);

    Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
    Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never);
    Assert.Null(trip.EndedAtUtc);
    Assert.Null(trip.Price);
  }

  [Fact]
  public void EndTrip_EndTimeHalfSecondBeforeStartTime_ReturnsInvalidTripWithoutChargingOrSaving()
  {
    Trip trip = GivenTrip();
    GivenNow(TimeSpan.FromSeconds(-0.5));

    EndTripResult result = Service.EndTrip(1);

    Assert.Equal(EndTripResult.InvalidTrip, result);
    Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
    Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never);
    Assert.Null(trip.EndedAtUtc);
    Assert.Null(trip.Price);
  }
}