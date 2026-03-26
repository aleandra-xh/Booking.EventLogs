
using Booking.EventLogs.Application.Abstractions.Contracts;
using Booking.EventLogs.Application.Abstractions.Persistence;
using Booking.EventLogs.Domain.Logs;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Booking.EventLogs.Infrastructure.Kafka;

public sealed class KafkaLogConsumerService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<KafkaLogConsumerService> _logger;
    private readonly IConfiguration _configuration;

    public KafkaLogConsumerService(
        IServiceScopeFactory scopeFactory,
        ILogger<KafkaLogConsumerService> logger,
        IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var bootstrapServers = _configuration["Kafka:BootstrapServers"] ?? "localhost:9092";
        var topic = _configuration["Kafka:Topic"] ?? "booking-logs";
        var groupId = _configuration["Kafka:GroupId"] ?? "booking-eventlogs-consumer-group";

        var config = new ConsumerConfig
        {
            BootstrapServers = bootstrapServers,
            GroupId = groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
        consumer.Subscribe(topic);

        _logger.LogInformation("Kafka log consumer started. Topic: {Topic}", topic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);
                if (result?.Message?.Value is null)
                    continue;

                var rawPayload = result.Message.Value;

                var logMessage = JsonSerializer.Deserialize<LogMessageDto>(
                    rawPayload,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (logMessage is null)
                    continue;

                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<ILogEntryRepository>();

                var logEntry = new LogEntry
                {
                    ExternalId = logMessage.ExternalId,
                    Service = logMessage.Service,
                    Level = logMessage.Level,
                    Message = logMessage.Message,
                    Exception = logMessage.Exception,
                    UserId = logMessage.UserId,
                    TraceId = logMessage.TraceId,
                    CreatedAtUtc = logMessage.CreatedAtUtc,
                    ConsumedAtUtc = DateTime.UtcNow,
                    RawPayload = rawPayload
                };

                await repository.AddAsync(logEntry, stoppingToken);
                await repository.SaveChangesAsync(stoppingToken);

                _logger.LogInformation("Consumed and saved log {ExternalId}", logEntry.ExternalId);
            }
            catch (ConsumeException ex)
            {
                _logger.LogError(ex, "Kafka consume error.");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Invalid log payload JSON.");
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in Kafka log consumer.");
            }
        }

        consumer.Close();
        _logger.LogInformation("Kafka log consumer stopped.");
    }
}