namespace CityBike.Api.Endpoints;

public static class AdminEndpoints
{
    private static readonly int[] CustomerIds = [42, 43];

    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/admin/customers", (
            HttpContext context,
            IConfiguration configuration) =>
        {
            bool hasKey = context.Request.Headers.TryGetValue("X-Api-Key", out var key);
            string? expectedKey = configuration["AdminApiKey"];

            if (string.IsNullOrWhiteSpace(expectedKey)
                || !hasKey
                || !string.Equals(key.ToString(), expectedKey, StringComparison.Ordinal))
            {
                return Results.Unauthorized();
            }

            return Results.Ok(CustomerIds);
        });

        return endpoints;
    }
}
