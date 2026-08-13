namespace Ambev.DeveloperEvaluation.Domain.Events;

public class SaleCreatedEvent : SaleEvent
{
    public SaleCreatedEvent(int saleId, string saleNumber, DateTime occurredAt) : base(saleId, occurredAt) =>
        SaleNumber = saleNumber;

    public string SaleNumber { get; }
}
