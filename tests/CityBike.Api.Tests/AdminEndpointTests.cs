using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CityBike.Api.Tests;

public class AdminEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AdminEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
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

    [Fact]
    public async Task GetAdminCustomers_WithKeyFromConfiguration_ReturnsOk()
    {
        HttpClient client = CreateClientWithAdminKey("another-key");

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/admin/customers");

        request.Headers.Add("X-Api-Key", "another-key");

        HttpResponseMessage response =
            await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAdminCustomers_WithOldKeyAfterConfigurationChange_ReturnsUnauthorized()
    {
        HttpClient client = CreateClientWithAdminKey("another-key");

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/admin/customers");

        request.Headers.Add("X-Api-Key", "test-admin-key");

        HttpResponseMessage response =
            await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private HttpClient CreateClientWithAdminKey(string adminKey)
    {
        return _factory
            .WithWebHostBuilder(builder => builder.UseSetting("AdminApiKey", adminKey))
            .CreateClient();
    }
}
