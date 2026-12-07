
using CityBike.Core;

namespace CityBike.Api.Endpoints;

public static class BookingEndpoints
{
  public static IEndpointRouteBuilder MapBookingEndpoints(
      this IEndpointRouteBuilder endpoints)
  {
    endpoints.MapPost("/api/bookings/{bikeId:int}",
        (int bikeId, BookingService bookingService) =>
        {
          var result = bookingService.Book(bikeId);

          return result switch
          {
            BookingResult.Unlocked =>
                    Results.Ok("Cykeln har låsts upp."),

            BookingResult.BikeNotFound =>
                    Results.NotFound("Cykeln finns inte."),

            BookingResult.BikeNotAvailable =>
                    Results.Conflict("Cykeln är inte tillgänglig."),

            BookingResult.BatteryTooLow =>
                    Results.Conflict("Cykeln har för låg batterinivå."),

            BookingResult.UnlockFailed =>
                    Results.Problem(
                        "Det gick inte att låsa upp cykeln.",
                        statusCode: 502),

            _ => Results.Problem()
          };
        });

    return endpoints;
  }
}
