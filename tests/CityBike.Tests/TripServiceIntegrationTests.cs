using CityBike.Core;

namespace CityBike.Tests;

public class TripServiceIntegrationTests
{
  private static readonly DateTime Start = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

  private readonly InMemoryTripRepository _repository = new();
  private readonly FixedClock _clock = new();
  private readonly RecordingPaymentClient _payments = new();
  private readonly TripService _service;

  public TripServiceIntegrationTests()
  {
    _service = new TripService(_repository, _payments, _clock, new PriceCalculator());
  }

  [Fact]
  public void EndTrip_ValidTrip_CalculatesPriceSavesTripAndChargesOnce()
  {
    _repository.Add(new Trip {
      Id = 1,
      BikeId = 7,
      CustomerId = 42,
      StartedAtUtc = Start
    });
    _clock.UtcNow = Start.AddSeconds(61);

    EndTripResult result = _service.EndTrip(1);

    Assert.Equal(EndTripResult.Completed, result);

    Trip? saved = _repository.GetById(1);
    Assert.NotNull(saved);
    Assert.Equal(Start.AddSeconds(61), saved.EndedAtUtc);
    Assert.Equal(15m, saved.Price);

    var charge = Assert.Single(_payments.Charges);
    Assert.Equal(42, charge.CustomerId);
    Assert.Equal(15m, charge.Amount);
  }

  [Fact]
  public void EndTrip_UnknownTrip_ReturnsTripNotFoundWithoutCharging()
  {
    _clock.UtcNow = Start.AddMinutes(5);

    EndTripResult result = _service.EndTrip(999);

    Assert.Equal(EndTripResult.TripNotFound, result);
    Assert.Empty(_payments.Charges);
  }

  private sealed class FixedClock : IClock
  {
    public DateTime UtcNow { get; set; }
  }

  private sealed class RecordingPaymentClient : IPaymentClient
  {
    public bool ShouldSucceed { get; set; } = true;
    public List<(int CustomerId, decimal Amount)> Charges { get; } = new();

    public bool Charge(int customerId, decimal amount)
    {
      Charges.Add((customerId, amount));
      return ShouldSucceed;
    }
  }
}