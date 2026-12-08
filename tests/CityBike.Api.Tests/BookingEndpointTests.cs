
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using CityBike.Core;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace CityBike.Api.Tests;

public class BookingEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>
{
  private readonly HttpClient _client;

  public BookingEndpointTests(
      WebApplicationFactory<Program> factory)
  {
    _client = factory.CreateClient();
  }

  [Fact]
  public async Task BookBike_UnknownId_ReturnsNotFound()
  {
    // Act
    HttpResponseMessage response =
        await _client.PostAsync("/api/bookings/99", null);

    // Assert
    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }

  [Fact]
  public async Task BookBike_AvailableBike_ReturnsOk()
  {
    // Act
    HttpResponseMessage response =
        await _client.PostAsync("/api/bookings/1", null);

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
  }
  [Fact]
  public async Task BookBike_BookedBike_ReturnsConflict()
  {
    // Act
    HttpResponseMessage response =
        await _client.PostAsync("/api/bookings/2", null);

    // Assert
    Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

    string responseText = await response.Content.ReadAsStringAsync();
    Assert.Contains("Cykeln är inte tillgänglig.", responseText);
  }
  [Fact]
  public async Task BookBike_LowBattery_ReturnsConflict()
  {
    // Act
    HttpResponseMessage response =
        await _client.PostAsync("/api/bookings/3", null);

    // Assert
    Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

    string responseText = await response.Content.ReadAsStringAsync();
    Assert.Contains("Cykeln har för låg batterinivå.", responseText);
  }
  [Fact]
  public async Task BookBike_UnlockFailed_ReturnsBadGateway()
  {
    // Arrange
    using var factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder =>
        {
          builder.ConfigureTestServices(services =>
          {
            services.AddScoped<IUnlockClient, FailedUnlockClient>();
          });
        });

    using HttpClient client = factory.CreateClient();

    // Act
    HttpResponseMessage response =
        await client.PostAsync("/api/bookings/1", null);

    // Assert
    Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
  }
  private sealed class FailedUnlockClient : IUnlockClient
  {
    public bool Unlock(int bikeId)
    {
      return false;
    }
  }
}

