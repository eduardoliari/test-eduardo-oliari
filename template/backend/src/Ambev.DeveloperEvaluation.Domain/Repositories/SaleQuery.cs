namespace Ambev.DeveloperEvaluation.Domain.Repositories;

public class SaleQuery
{
    public int Page { get; set; }
    public int Size { get; set; }
    public string? Order { get; set; }
    public string? SaleNumber { get; set; }
    public string? CustomerName { get; set; }
    public string? BranchName { get; set; }
    public bool? IsCancelled { get; set; }
    public DateTime? MinimumDate { get; set; }
    public DateTime? MaximumDate { get; set; }
    public bool MaximumDateExclusive { get; set; }
    public decimal? MinimumTotal { get; set; }
    public decimal? MaximumTotal { get; set; }
}
