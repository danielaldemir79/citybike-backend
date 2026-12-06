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

    [Theory]
    [InlineData(0, 10)]
    [InlineData(60, 12.5)]
    [InlineData(1080, 55)]
    [InlineData(6000, 250)]
    public async Task GetPrice_ValidSeconds_ReturnsExpectedPrice(int seconds, double expectedPrice)
    {
        HttpResponseMessage response = await _client.GetAsync($"/api/price?seconds={seconds}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        PriceResponse? body = await response.Content.ReadFromJsonAsync<PriceResponse>();

        Assert.NotNull(body);
        Assert.Equal(seconds, body.Seconds);
        Assert.Equal((decimal)expectedPrice, body.Price);
    }

    [Theory]
    [InlineData("/api/price?seconds=abc")]
    [InlineData("/api/price?seconds=1.5")]
    [InlineData("/api/price")]
    public async Task GetPrice_InvalidInput_ReturnsBadRequest(string url)
    {
        HttpResponseMessage response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetPrice_NegativeSeconds_ReturnsClearErrorMessage()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/price?seconds=-5");

        string body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("får inte vara negativt", body);
    }
}
