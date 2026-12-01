using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CityBike.Api.Tests;

public record BikeResponse(int Id, string Status, int BatteryPercent);

public class BikeEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public BikeEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetBike_UnknownId_ReturnsNotFound()
    {
        HttpResponseMessage response =
            await _client.GetAsync("/api/bikes/99");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetBike_KnownId_ReturnsBatteryPercent82()
    {
        HttpResponseMessage response =
            await _client.GetAsync("/api/bikes/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        BikeResponse? body =
            await response.Content.ReadFromJsonAsync<BikeResponse>();

        Assert.NotNull(body);
        Assert.Equal(82, body.BatteryPercent);
    }
}
