using CityBike.Core;

namespace CityBike.Api.Endpoints;

public static class BikeEndpoints
{
    public static IEndpointRouteBuilder MapBikeEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/bikes/{id:int}", (int id, IBikeRepository bikes) =>
        {
            Bike? bike = bikes.GetById(id);

            return bike is null ? Results.NotFound() : Results.Ok(bike);
        });

        return endpoints;
    }
}
