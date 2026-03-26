
using Booking.EventLogs.Infrastructure.DependencyInjection;
using Booking.EventLogs.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();

app.MapOpenApi();

app.MapGet("/", () => Results.Ok("Booking.EventLogs API is running."));
app.MapLogEndpoints();

app.Run();