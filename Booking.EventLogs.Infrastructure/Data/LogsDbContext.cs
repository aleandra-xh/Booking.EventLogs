
using Booking.EventLogs.Domain.Logs;
using Microsoft.EntityFrameworkCore;

namespace Booking.EventLogs.Infrastructure.Data;

public class LogsDbContext : DbContext
{
    public LogsDbContext(DbContextOptions<LogsDbContext> options) : base(options)
    {
    }

    public DbSet<LogEntry> LogEntries => Set<LogEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LogEntry>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Service)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Level)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Message)
                .HasMaxLength(2000)
                .IsRequired();

            entity.Property(x => x.Exception)
                .HasMaxLength(4000);

            entity.Property(x => x.TraceId)
                .HasMaxLength(200);

            entity.Property(x => x.RawPayload)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            entity.HasIndex(x => x.ExternalId)
                .IsUnique();

            entity.HasIndex(x => x.CreatedAtUtc);
        });
    }
}