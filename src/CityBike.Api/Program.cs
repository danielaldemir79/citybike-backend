using CityBike.Api.Endpoints;
using CityBike.Api.Repositories;
using CityBike.Core;
using CityBike.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PriceCalculator>();
builder.Services.AddSingleton<IBikeRepository, InMemoryBikeRepository>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<IUnlockClient, SimulatedUnlockClient>();

var app = builder.Build();

app.MapPriceEndpoints();
app.MapBikeEndpoints();
app.MapBookingEndpoints();
app.MapAdminEndpoints();

app.Run();

public partial class Program { }
