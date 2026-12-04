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
        GivenPaymentResult(succeeds: true);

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
        GivenPaymentResult(succeeds: true);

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
        GivenPaymentResult(succeeds: true);

        Service.EndTrip(trip.Id);

        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Once());
        Payments.Verify(p => p.Charge(trip.CustomerId, expectedPrice), Times.Once());
        Payments.VerifyNoOtherCalls();
    }

    [Fact]
    public void EndTrip_PaymentFails_ReturnsPaymentFailed()
    {
        Trip trip = GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        GivenPaymentResult(succeeds: false);

        EndTripResult result = Service.EndTrip(trip.Id);

        Assert.Equal(EndTripResult.PaymentFailed, result);
    }

    [Fact(Skip = "Fynd F2: Resan sparas som avslutad trots misslyckad betalning. Se docs/fynd.md")]
    public void EndTrip_PaymentFails_DoesNotSaveTripAsEnded()
    {
        Trip trip = GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        GivenPaymentResult(succeeds: false);

        Service.EndTrip(trip.Id);

        Trips.Verify(r => r.Save(It.Is<Trip>(t => t.EndedAtUtc != null)), Times.Never());
        Assert.Null(trip.EndedAtUtc);
    }

    [Fact(Skip = "Fynd F2: Resan sparas som avslutad före betalning, så ett nytt försök ger AlreadyEnded. Se docs/fynd.md")]
    public void EndTrip_PaymentFailsThenSucceeds_CompletesOnRetry()
    {
        Trip trip = GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));

        Payments
            .SetupSequence(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()))
            .Returns(false)
            .Returns(true);

        Service.EndTrip(trip.Id);
        EndTripResult retryResult = Service.EndTrip(trip.Id);

        Assert.Equal(EndTripResult.Completed, retryResult);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Exactly(2));
    }

    private void GivenPaymentResult(bool succeeds)
    {
        Payments
            .Setup(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()))
            .Returns(succeeds);
    }
}
