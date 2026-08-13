namespace Ambev.DeveloperEvaluation.Domain.Events;

public class ItemCancelledEvent : SaleEvent
{
    public ItemCancelledEvent(int saleId, int itemId, DateTime occurredAt) : base(saleId, occurredAt) =>
        ItemId = itemId;

    public int ItemId { get; }
}
