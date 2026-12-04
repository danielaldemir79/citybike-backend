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
  public void EndTrip_18MinuteTrip_Charges55OnceAndSecondEndGivesAlreadyEnded()
  {
    GivenTrip();
    _clock.UtcNow = Start.AddMinutes(18);

    EndTripResult first = _service.EndTrip(1);
    EndTripResult second = _service.EndTrip(1);

    Assert.Equal(EndTripResult.Completed, first);
    Assert.Equal(EndTripResult.AlreadyEnded, second);

    Trip? saved = _repository.GetById(1);
    Assert.NotNull(saved);
    Assert.Equal(Start.AddMinutes(18), saved.EndedAtUtc);
    Assert.Equal(55m, saved.Price);

    var charge = Assert.Single(_payments.Charges);
    Assert.Equal(42, charge.CustomerId);
    Assert.Equal(55m, charge.Amount);
  }

  [Fact(Skip = "Fynd F2: Resan sparas som avslutad före betalning, så ett nytt försök ger AlreadyEnded. Se docs/fynd.md")]
  public void EndTrip_PaymentFailsThenRetrySucceeds_CompletesOnSecondAttempt()
  {
    GivenTrip();
    _clock.UtcNow = Start.AddMinutes(18);

    _payments.ShouldSucceed = false;
    EndTripResult first = _service.EndTrip(1);

    Assert.Equal(EndTripResult.PaymentFailed, first);
    Assert.Null(_repository.GetById(1)!.EndedAtUtc);

    _payments.ShouldSucceed = true;
    EndTripResult second = _service.EndTrip(1);

    Assert.Equal(EndTripResult.Completed, second);
    Assert.Equal(2, _payments.Charges.Count);
    Assert.All(_payments.Charges, c => Assert.Equal(55m, c.Amount));
    Assert.Equal(55m, _repository.GetById(1)!.Price);
  }

  [Fact]
  public void EndTrip_UnknownTrip_ReturnsTripNotFoundWithoutCharging()
  {
    _clock.UtcNow = Start.AddMinutes(5);

    EndTripResult result = _service.EndTrip(999);

    Assert.Equal(EndTripResult.TripNotFound, result);
    Assert.Empty(_payments.Charges);
  }

  private void GivenTrip()
  {
    _repository.Add(new Trip {
      Id = 1,
      BikeId = 7,
      CustomerId = 42,
      StartedAtUtc = Start
    });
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