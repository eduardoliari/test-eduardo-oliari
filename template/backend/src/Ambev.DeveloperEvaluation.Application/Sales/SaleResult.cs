using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales;

public class SaleResult
{
    public int Id { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public bool IsCancelled { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public IReadOnlyCollection<SaleItemResult> Items { get; set; } = [];

    public static SaleResult FromEntity(Sale sale) => new()
    {
        Id = sale.Id,
        SaleNumber = sale.SaleNumber,
        SaleDate = sale.SaleDate,
        CustomerId = sale.CustomerId,
        CustomerName = sale.CustomerName,
        BranchId = sale.BranchId,
        BranchName = sale.BranchName,
        TotalAmount = sale.TotalAmount,
        IsCancelled = sale.IsCancelled,
        CreatedAt = sale.CreatedAt,
        UpdatedAt = sale.UpdatedAt,
        Items = sale.Items.Select(item => new SaleItemResult
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            DiscountPercentage = item.DiscountPercentage,
            DiscountAmount = item.DiscountAmount,
            TotalAmount = item.TotalAmount,
            IsCancelled = item.IsCancelled
        }).ToArray()
    };
}
