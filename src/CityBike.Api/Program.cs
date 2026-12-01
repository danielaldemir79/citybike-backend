using CityBike.Api.Endpoints;
using CityBike.Api.Repositories;
using CityBike.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PriceCalculator>();
builder.Services.AddSingleton<IBikeRepository, InMemoryBikeRepository>();

var app = builder.Build();

app.MapPriceEndpoints();
app.MapBikeEndpoints();
app.MapBookingEndpoints();
app.MapAdminEndpoints();

app.Run();

public partial class Program { }
