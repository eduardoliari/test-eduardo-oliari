using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;

public class CancelSaleItemHandler : IRequestHandler<CancelSaleItemCommand, SaleResult>
{
    private readonly ISaleRepository _repository;
    private readonly ISaleEventPublisher _eventPublisher;

    public CancelSaleItemHandler(ISaleRepository repository, ISaleEventPublisher eventPublisher)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
    }

    public async Task<SaleResult> Handle(CancelSaleItemCommand request, CancellationToken cancellationToken)
    {
        await new CancelSaleItemValidator().ValidateAndThrowAsync(request, cancellationToken);
        var sale = await _repository.GetByIdAsync(request.SaleId, true, cancellationToken)
            ?? throw new KeyNotFoundException($"Sale with ID {request.SaleId} was not found");
        if (sale.CancelItem(request.ItemId))
        {
            await _repository.SaveChangesAsync(cancellationToken);
            await _eventPublisher.PublishAsync(
                new ItemCancelledEvent(sale.Id, request.ItemId, DateTime.UtcNow), cancellationToken);
        }
        return SaleResult.FromEntity(sale);
    }
}
