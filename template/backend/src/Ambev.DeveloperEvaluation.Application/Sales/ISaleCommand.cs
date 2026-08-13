namespace Ambev.DeveloperEvaluation.Application.Sales;

public interface ISaleCommand
{
    string SaleNumber { get; }
    DateTime SaleDate { get; }
    int CustomerId { get; }
    string CustomerName { get; }
    int BranchId { get; }
    string BranchName { get; }
    IReadOnlyCollection<SaleItemInput> Items { get; }
}
