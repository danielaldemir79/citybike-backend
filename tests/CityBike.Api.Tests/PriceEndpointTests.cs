using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CityBike.Api.Tests;

public record PriceResponse(int Seconds, decimal Price);

public record ErrorResponse(string Error);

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

    public static TheoryData<int, decimal> ValidPrices => new()
    {
        { 0, 10m },       // P1: bara upplåsning
        { 60, 12.50m },   // exakt en minut
        { 1080, 55m },    // 18 minuter, systembeskrivningens exempel
        { 5700, 247.50m }, // 95 minuter, sista priset under taket
        { 5701, 250m },   // 96 påbörjade minuter, taket nås (P3)
        { 6000, 250m },   // 100 minuter, begränsas av P3
    };

    [Theory]
    [MemberData(nameof(ValidPrices))]
    public async Task GetPrice_ValidSeconds_ReturnsExpectedPrice(int seconds, decimal expectedPrice)
    {
        HttpResponseMessage response = await _client.GetAsync($"/api/price?seconds={seconds}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        PriceResponse? body = await response.Content.ReadFromJsonAsync<PriceResponse>();

        Assert.NotNull(body);
        Assert.Equal(seconds, body.Seconds);
        Assert.Equal(expectedPrice, body.Price);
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

    [Theory]
    [InlineData(-1)]  // gränsvärde, första ogiltiga värdet
    [InlineData(-5)]
    public async Task GetPrice_NegativeSeconds_ReturnsBadRequestWithClearErrorMessage(int seconds)
    {
        HttpResponseMessage response = await _client.GetAsync($"/api/price?seconds={seconds}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        ErrorResponse? body = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.NotNull(body);
        Assert.Contains("får inte vara negativt", body.Error);
    }
}
