using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales;

public static class SaleFactory
{
    public static Sale Create(ISaleCommand command)
    {
        return new Sale(CreateDetails(command));
    }

    public static void Update(Sale sale, ISaleCommand command)
    {
        sale.Update(CreateDetails(command));
    }

    private static SaleDetails CreateDetails(ISaleCommand command)
    {
        return new SaleDetails
        {
            SaleNumber = command.SaleNumber.Trim(),
            SaleDate = command.SaleDate,
            CustomerId = command.CustomerId,
            CustomerName = command.CustomerName,
            BranchId = command.BranchId,
            BranchName = command.BranchName,
            Items = command.Items.Select(item =>
                new SaleItem(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice))
        };
    }
}
