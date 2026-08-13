namespace Ambev.DeveloperEvaluation.Domain.Events;

public interface ISaleEventPublisher
{
    Task PublishAsync(ISaleEvent saleEvent, CancellationToken cancellationToken = default);
}
