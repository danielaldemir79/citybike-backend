using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CityBike.Api.Tests;

public record PriceResponse(int Seconds, decimal Price);

public class PriceEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PriceEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetPrice_61Seconds_Returns15()
    {
        HttpResponseMessage response =
            await _client.GetAsync("/api/price?seconds=61");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        PriceResponse? body =
            await response.Content.ReadFromJsonAsync<PriceResponse>();

        Assert.NotNull(body);
        Assert.Equal(15m, body.Price);
    }

    [Fact]
    public async Task GetPrice_NegativeSeconds_ReturnsBadRequest()
    {
        HttpResponseMessage response =
            await _client.GetAsync("/api/price?seconds=-5");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
