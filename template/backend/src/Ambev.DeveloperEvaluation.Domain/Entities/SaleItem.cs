namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class SaleItem
{
    private SaleItem()
    {
    }

    public SaleItem(int productId, string productName, int quantity, decimal unitPrice)
    {
        ProductId = productId <= 0
            ? throw new DomainException("Product ID is required")
            : productId;
        ProductName = string.IsNullOrWhiteSpace(productName)
            ? throw new DomainException("Product name is required")
            : productName.Trim();
        if (ProductName.Length > 150)
            throw new DomainException("Product name cannot exceed 150 characters");
        if (quantity is < 1 or > 20)
            throw new DomainException("Product quantity must be between 1 and 20");
        if (unitPrice <= 0)
            throw new DomainException("Unit price must be greater than zero");
        if (decimal.Round(unitPrice, 2) != unitPrice || unitPrice > 9999999999999999.99m)
            throw new DomainException("Unit price must fit an 18-digit monetary value with at most two decimal places");

        Quantity = quantity;
        UnitPrice = unitPrice;
        DiscountPercentage = quantity >= 10 ? 20m : quantity >= 4 ? 10m : 0m;
        TotalAmount = Quantity * UnitPrice - DiscountAmount;
    }

    public int Id { get; private set; }
    public int SaleId { get; private set; }
    public int ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public decimal DiscountAmount => decimal.Round(Quantity * UnitPrice * DiscountPercentage / 100m, 2, MidpointRounding.AwayFromZero);
    public decimal TotalAmount { get; private set; }
    public bool IsCancelled { get; private set; }

    public bool Cancel()
    {
        if (IsCancelled)
            return false;
        IsCancelled = true;
        return true;
    }
}
