using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSale;

public class GetSaleHandler : IRequestHandler<GetSaleQuery, SaleResult>
{
    private readonly ISaleRepository _repository;

    public GetSaleHandler(ISaleRepository repository) => _repository = repository;

    public async Task<SaleResult> Handle(GetSaleQuery request, CancellationToken cancellationToken)
    {
        await new GetSaleValidator().ValidateAndThrowAsync(request, cancellationToken);
        var sale = await _repository.GetByIdAsync(request.Id, cancellationToken: cancellationToken)
            ?? throw new KeyNotFoundException($"Sale with ID {request.Id} was not found");
        return SaleResult.FromEntity(sale);
    }
}
