namespace Ambev.DeveloperEvaluation.Domain.Events;

public abstract class SaleEvent : ISaleEvent
{
    protected SaleEvent(int saleId, DateTime occurredAt)
    {
        SaleId = saleId;
        OccurredAt = occurredAt;
    }

    public int SaleId { get; }
    public DateTime OccurredAt { get; }
}
