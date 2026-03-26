
using Booking.EventLogs.Domain.Logs;

namespace Booking.EventLogs.Application.Abstractions.Persistence;

public interface ILogEntryRepository
{
    Task AddAsync(LogEntry logEntry, CancellationToken ct = default);
    Task<List<LogEntry>> GetRecentAsync(int page, int pageSize, CancellationToken ct = default);
    Task<LogEntry?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}