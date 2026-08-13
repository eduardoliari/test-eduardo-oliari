namespace Ambev.DeveloperEvaluation.Domain.Events;

public interface ISaleEvent
{
    int SaleId { get; }
    DateTime OccurredAt { get; }
}
