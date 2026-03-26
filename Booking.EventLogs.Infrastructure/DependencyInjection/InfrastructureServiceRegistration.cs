
using Booking.EventLogs.Application.Abstractions.Persistence;
using Booking.EventLogs.Infrastructure.Data;
using Booking.EventLogs.Infrastructure.Kafka;
using Booking.EventLogs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.EventLogs.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<LogsDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ILogEntryRepository, LogEntryRepository>();
        services.AddHostedService<KafkaLogConsumerService>();

        return services;
    }
}