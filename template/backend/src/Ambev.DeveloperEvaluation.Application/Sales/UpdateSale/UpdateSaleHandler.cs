using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, SaleResult>
{
    private readonly ISaleRepository _repository;
    private readonly ISaleEventPublisher _eventPublisher;

    public UpdateSaleHandler(ISaleRepository repository, ISaleEventPublisher eventPublisher)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
    }

    public async Task<SaleResult> Handle(UpdateSaleCommand request, CancellationToken cancellationToken)
    {
        await new UpdateSaleValidator().ValidateAndThrowAsync(request, cancellationToken);
        var sale = await _repository.GetByIdAsync(request.Id, true, cancellationToken)
            ?? throw new KeyNotFoundException($"Sale with ID {request.Id} was not found");
        var saleNumber = request.SaleNumber.Trim();
        if (await _repository.SaleNumberExistsAsync(saleNumber, request.Id, cancellationToken))
            throw new InvalidOperationException($"Sale number '{saleNumber}' already exists");

        SaleFactory.Update(sale, request);
        await _repository.SaveChangesAsync(cancellationToken);
        await _eventPublisher.PublishAsync(
            new SaleModifiedEvent(sale.Id, sale.SaleNumber, DateTime.UtcNow), cancellationToken);
        return SaleResult.FromEntity(sale);
    }
}
