using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CityBike.Api.Tests;

public record BikeResponse(int Id, string Status, int BatteryPercent);

public class BikeEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly string[] ExpectedPropertyNames = ["id", "status", "batteryPercent"];

    private readonly HttpClient _client;

    public BikeEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData(1, "Available", 82)]
    [InlineData(2, "Booked", 64)]
    [InlineData(3, "Available", 7)]
    public async Task GetBike_KnownId_ReturnsIdStatusAndBattery(int id, string expectedStatus, int expectedBatteryPercent)
    {
        HttpResponseMessage response = await _client.GetAsync($"/api/bikes/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        BikeResponse? body = await response.Content.ReadFromJsonAsync<BikeResponse>();

        Assert.NotNull(body);
        Assert.Equal(id, body.Id);
        Assert.Equal(expectedStatus, body.Status);
        Assert.Equal(expectedBatteryPercent, body.BatteryPercent);
    }

    [Fact]
    public async Task GetBike_KnownId_ReturnsJsonContract()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/bikes/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        using JsonDocument document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        JsonElement root = document.RootElement;

        Assert.Equal(ExpectedPropertyNames.Order(), root.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(JsonValueKind.Number, root.GetProperty("id").ValueKind);
        Assert.Equal(JsonValueKind.String, root.GetProperty("status").ValueKind);
        Assert.Equal(JsonValueKind.Number, root.GetProperty("batteryPercent").ValueKind);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(99)]
    public async Task GetBike_UnknownId_ReturnsNotFound(int id)
    {
        HttpResponseMessage response = await _client.GetAsync($"/api/bikes/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetBike_NonNumericId_ReturnsNotFoundBecauseOfRouteConstraint()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/bikes/abc");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
