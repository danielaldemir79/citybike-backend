using CityBike.Core;

namespace CityBike.Api.Endpoints;

public static class PriceEndpoints
{
    public static IEndpointRouteBuilder MapPriceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/price", (int seconds, PriceCalculator calculator) =>
        {
            if (seconds < 0)
            {
                return Results.BadRequest(new { error = "seconds får inte vara negativt." });
            }

            return Results.Ok(new { seconds, price = calculator.Calculate(seconds) });
        });

        return endpoints;
    }
}
