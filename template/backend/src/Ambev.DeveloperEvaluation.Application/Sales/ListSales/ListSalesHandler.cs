using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.ListSales;

public class ListSalesHandler : IRequestHandler<ListSalesQuery, SaleListResult>
{
    private readonly ISaleRepository _repository;

    public ListSalesHandler(ISaleRepository repository) => _repository = repository;

    public async Task<SaleListResult> Handle(ListSalesQuery request, CancellationToken cancellationToken)
    {
        await new ListSalesValidator().ValidateAndThrowAsync(request, cancellationToken);
        var page = await _repository.ListAsync(new SaleQuery
        {
            Page = request.Page,
            Size = request.Size,
            Order = request.Order,
            SaleNumber = request.SaleNumber,
            CustomerName = request.CustomerName,
            BranchName = request.BranchName,
            IsCancelled = request.IsCancelled,
            MinimumDate = request.MinimumDate,
            MaximumDate = request.MaximumDate,
            MaximumDateExclusive = request.MaximumDateExclusive,
            MinimumTotal = request.MinimumTotal,
            MaximumTotal = request.MaximumTotal
        }, cancellationToken);
        return new SaleListResult
        {
            Data = page.Items.Select(SaleResult.FromEntity).ToArray(),
            TotalItems = page.TotalItems,
            CurrentPage = request.Page,
            TotalPages = (int)Math.Ceiling(page.TotalItems / (double)request.Size)
        };
    }
}
