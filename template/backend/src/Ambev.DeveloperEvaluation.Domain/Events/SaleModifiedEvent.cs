namespace Ambev.DeveloperEvaluation.Domain.Events;

public class SaleModifiedEvent : SaleEvent
{
    public SaleModifiedEvent(int saleId, string saleNumber, DateTime occurredAt) : base(saleId, occurredAt) =>
        SaleNumber = saleNumber;

    public string SaleNumber { get; }
}
