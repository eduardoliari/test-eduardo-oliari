namespace Ambev.DeveloperEvaluation.Domain.Events;

public class SaleCancelledEvent : SaleEvent
{
    public SaleCancelledEvent(int saleId, string saleNumber, DateTime occurredAt) : base(saleId, occurredAt) =>
        SaleNumber = saleNumber;

    public string SaleNumber { get; }
}
