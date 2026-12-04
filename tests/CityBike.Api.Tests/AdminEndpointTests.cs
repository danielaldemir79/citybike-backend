using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CityBike.Api.Tests;

public class AdminEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string AdminCustomersPath = "/api/admin/customers";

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
            await _client.GetAsync(AdminCustomersPath);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAdminCustomers_WithWrongKey_ReturnsUnauthorized()
    {
        HttpResponseMessage response =
            await _client.SendAsync(CreateAdminRequest("wrong-key"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAdminCustomers_WithKey_ReturnsOk()
    {
        HttpResponseMessage response =
            await _client.SendAsync(CreateAdminRequest("test-admin-key"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAdminCustomers_WithKey_ReturnsCustomerIdsWithoutNames()
    {
        HttpResponseMessage response =
            await _client.SendAsync(CreateAdminRequest("test-admin-key"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        int[]? customerIds = await response.Content.ReadFromJsonAsync<int[]>();

        Assert.Equal(new[] { 42, 43 }, customerIds);
    }

    [Fact]
    public async Task GetAdminCustomers_WithKeyFromConfiguration_ReturnsOk()
    {
        HttpClient client = CreateClientWithAdminKey("another-key");

        HttpResponseMessage response =
            await client.SendAsync(CreateAdminRequest("another-key"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAdminCustomers_WithOldKeyAfterConfigurationChange_ReturnsUnauthorized()
    {
        HttpClient client = CreateClientWithAdminKey("another-key");

        HttpResponseMessage response =
            await client.SendAsync(CreateAdminRequest("test-admin-key"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static HttpRequestMessage CreateAdminRequest(string apiKey)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, AdminCustomersPath);
        request.Headers.Add("X-Api-Key", apiKey);
        return request;
    }

    private HttpClient CreateClientWithAdminKey(string adminKey)
    {
        return _factory
            .WithWebHostBuilder(builder => builder.UseSetting("AdminApiKey", adminKey))
            .CreateClient();
    }
}
