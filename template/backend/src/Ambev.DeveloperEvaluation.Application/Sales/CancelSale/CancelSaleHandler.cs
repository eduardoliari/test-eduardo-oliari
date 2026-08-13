using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSale;

public class CancelSaleHandler : IRequestHandler<CancelSaleCommand, SaleResult>
{
    private readonly ISaleRepository _repository;
    private readonly ISaleEventPublisher _eventPublisher;

    public CancelSaleHandler(ISaleRepository repository, ISaleEventPublisher eventPublisher)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
    }

    public async Task<SaleResult> Handle(CancelSaleCommand request, CancellationToken cancellationToken)
    {
        await new CancelSaleValidator().ValidateAndThrowAsync(request, cancellationToken);
        var sale = await _repository.GetByIdAsync(request.Id, true, cancellationToken)
            ?? throw new KeyNotFoundException($"Sale with ID {request.Id} was not found");
        if (sale.Cancel())
        {
            await _repository.SaveChangesAsync(cancellationToken);
            await _eventPublisher.PublishAsync(
                new SaleCancelledEvent(sale.Id, sale.SaleNumber, DateTime.UtcNow), cancellationToken);
        }
        return SaleResult.FromEntity(sale);
    }
}
