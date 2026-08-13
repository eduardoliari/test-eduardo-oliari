namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class SaleDetails
{
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public IEnumerable<SaleItem> Items { get; set; } = [];
}
