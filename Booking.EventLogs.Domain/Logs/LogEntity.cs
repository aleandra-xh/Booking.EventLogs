
namespace Booking.EventLogs.Domain.Logs;

public class LogEntry
{
    public int Id { get; set; }

    public Guid ExternalId { get; set; }

    public string Service { get; set; } = null!;
    public string Level { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? Exception { get; set; }

    public Guid? UserId { get; set; }
    public string? TraceId { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime ConsumedAtUtc { get; set; }

    public string RawPayload { get; set; } = null!;
}