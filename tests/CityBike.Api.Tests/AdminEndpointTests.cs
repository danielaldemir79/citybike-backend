using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CityBike.Api.Tests;

public class AdminEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AdminEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAdminCustomers_WithoutKey_ReturnsUnauthorized()
    {
        HttpResponseMessage response =
            await _client.GetAsync("/api/admin/customers");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAdminCustomers_WithWrongKey_ReturnsUnauthorized()
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/admin/customers");

        request.Headers.Add("X-Api-Key", "wrong-key");

        HttpResponseMessage response =
            await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAdminCustomers_WithKey_ReturnsOk()
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/admin/customers");

        request.Headers.Add("X-Api-Key", "test-admin-key");

        HttpResponseMessage response =
            await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
