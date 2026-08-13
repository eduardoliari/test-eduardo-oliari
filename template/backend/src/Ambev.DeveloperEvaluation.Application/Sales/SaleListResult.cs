namespace Ambev.DeveloperEvaluation.Application.Sales;

public class SaleListResult
{
    public IReadOnlyCollection<SaleResult> Data { get; set; } = [];
    public int TotalItems { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
}
