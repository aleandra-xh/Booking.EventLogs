
namespace Booking.EventLogs.Application.Abstractions.Contracts;
public sealed record LogMessageDto(
    Guid ExternalId,
    string Service,
    string Level,
    string Message,
    string? Exception,
    Guid? UserId,
    string? TraceId,
    DateTime CreatedAtUtc
);