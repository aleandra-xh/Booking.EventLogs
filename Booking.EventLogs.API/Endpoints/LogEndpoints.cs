
using Booking.EventLogs.Application.Abstractions.Persistence;

namespace Booking.EventLogs.Api.Endpoints;

public static class LogEndpoints
{
    public static void MapLogEndpoints(this WebApplication app)
    {
        app.MapGet("/v1/logs", async (
            int page,
            int pageSize,
            ILogEntryRepository repository,
            CancellationToken ct) =>
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;

            var items = await repository.GetRecentAsync(page, pageSize, ct);
            var totalCount = await repository.CountAsync(ct);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return Results.Ok(new
            {
                items,
                totalCount,
                page,
                pageSize,
                totalPages
            });
        });

        app.MapGet("/v1/logs/{id:int}", async (
            int id,
            ILogEntryRepository repository,
            CancellationToken ct) =>
        {
            var item = await repository.GetByIdAsync(id, ct);
            return item is null ? Results.NotFound() : Results.Ok(item);
        });
    }
}