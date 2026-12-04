using CityBike.Core;
using Xunit;
using Moq;

namespace CityBike.Tests;

public class TripServiceT3Tests : TripServiceTestBase
{
  [Theory]
  [InlineData(0, "10.00")]
  [InlineData(59, "12.50")]
  [InlineData(60, "12.50")]
  [InlineData(61, "15.00")]
  [InlineData(1080, "55.00")]
  public void EndTrip_ShouldCalculateCorrectPrice(
      int seconds, string expectedPrice)
  {
    // Arrange
    var trip = GivenTrip();
    GivenNow(TimeSpan.FromSeconds(seconds));
    decimal expected = decimal.Parse(
    expectedPrice,
    System.Globalization.CultureInfo.InvariantCulture);
    Payments.Setup(p => p.Charge(
        trip.CustomerId, decimal.Parse(expectedPrice,
            System.Globalization.CultureInfo.InvariantCulture)))
        .Returns(true);

    // Act
    var result = Service.EndTrip(trip.Id);

    // Assert
    Assert.Equal(decimal.Parse(expectedPrice,
        System.Globalization.CultureInfo.InvariantCulture), trip.Price);

    Assert.Equal(EndTripResult.Completed, result);
    Payments.Verify(
    p => p.Charge(trip.CustomerId, expected),
    Times.Once);

    Trips.Verify(
        r => r.Save(trip),
        Times.Once);
  }

  [Fact(Skip = "T3-01: Fel vid 60,5 sekunder. Se docs/fynd.md")]
  public void EndTrip_After60Point5Seconds_ShouldCost15()
  {
    // Arrange
    var trip = GivenTrip();
    GivenNow(TimeSpan.FromMilliseconds(60500));

    Payments.Setup(p => p.Charge(trip.CustomerId, 15m))
            .Returns(true);

    // Act
    var result = Service.EndTrip(trip.Id);

    // Assert
    Assert.Equal(15m, trip.Price);
    Assert.Equal(EndTripResult.Completed, result);
  }

}