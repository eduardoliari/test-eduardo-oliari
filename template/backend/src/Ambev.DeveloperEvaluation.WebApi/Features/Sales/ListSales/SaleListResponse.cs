namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.ListSales;

public class SaleListResponse
{
    public IReadOnlyCollection<SaleResponse> Data { get; set; } = [];
    public int TotalItems { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
}
