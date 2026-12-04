using CityBike.Core;
using Xunit;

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
  }
}