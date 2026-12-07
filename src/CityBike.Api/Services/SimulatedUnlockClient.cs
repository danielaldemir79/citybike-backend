using CityBike.Core;

namespace CityBike.Api.Services;

public class SimulatedUnlockClient : IUnlockClient
{
  public bool Unlock(int bikeId)
  {
    return true;
  }
}