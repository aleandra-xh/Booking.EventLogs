
using Booking.EventLogs.Application.Abstractions.Persistence;
using Booking.EventLogs.Domain.Logs;
using Booking.EventLogs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Booking.EventLogs.Infrastructure.Persistence;

public sealed class LogEntryRepository : ILogEntryRepository
{
    private readonly LogsDbContext _context;

    public LogEntryRepository(LogsDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(LogEntry logEntry, CancellationToken ct = default)
    {
        await _context.LogEntries.AddAsync(logEntry, ct);
    }

    public async Task<List<LogEntry>> GetRecentAsync(int page, int pageSize, CancellationToken ct = default)
    {
        return await _context.LogEntries
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<LogEntry?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.LogEntries
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<int> CountAsync(CancellationToken ct = default)
    {
        return await _context.LogEntries.CountAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}