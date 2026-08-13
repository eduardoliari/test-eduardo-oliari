using Ambev.DeveloperEvaluation.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.IoC;

public class LoggingSaleEventPublisher : ISaleEventPublisher
{
    private readonly ILogger<LoggingSaleEventPublisher> _logger;

    public LoggingSaleEventPublisher(ILogger<LoggingSaleEventPublisher> logger) => _logger = logger;

    public Task PublishAsync(ISaleEvent saleEvent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Sales event {EventType} for sale {SaleId} occurred at {OccurredAt}",
            saleEvent.GetType().Name,
            saleEvent.SaleId,
            saleEvent.OccurredAt);
        return Task.CompletedTask;
    }
}
