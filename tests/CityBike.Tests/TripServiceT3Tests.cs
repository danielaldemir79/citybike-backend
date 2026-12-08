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

  [Theory]
  [InlineData(59500, 12.5)]
  [InlineData(60000, 12.5)]
  [InlineData(60500, 15.0)]
  public void EndTrip_WithFractionalSeconds_ShouldCalculateCorrectPrice(
      int milliseconds, double expectedPrice)
  {
    // Arrange
    var trip = GivenTrip();
    GivenNow(TimeSpan.FromMilliseconds(milliseconds));

    decimal expected = (decimal)expectedPrice;

    Payments.Setup(p => p.Charge(trip.CustomerId, expected))
            .Returns(true);

    // Act
    var result = Service.EndTrip(trip.Id);

    // Assert
    Assert.Equal(expected, trip.Price);
    Assert.Equal(EndTripResult.Completed, result);
  }

}