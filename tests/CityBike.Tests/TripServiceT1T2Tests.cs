using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT1T2Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge()
    {
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);

        EndTripResult result = Service.EndTrip(99);

        Assert.Equal(EndTripResult.TripNotFound, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }

    [Fact]
    public void EndTrip_UnknownTrip_DoesNotSaveAnything()
    {
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);

        Service.EndTrip(99);

        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
    }

    [Fact]
    public void EndTrip_AlreadyEndedTrip_ReturnsAlreadyEnded()
    {
        Trip trip = GivenTrip();
        trip.EndedAtUtc = Start.AddMinutes(10);

        EndTripResult result = Service.EndTrip(trip.Id);

        Assert.Equal(EndTripResult.AlreadyEnded, result);
    }

    [Fact]
    public void EndTrip_AlreadyEndedTrip_DoesNotCharge()
    {
        Trip trip = GivenTrip();
        trip.EndedAtUtc = Start.AddMinutes(10);

        Service.EndTrip(trip.Id);

        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }
}


