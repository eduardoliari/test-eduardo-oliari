using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.CreateSale;

public class CreateSaleHandler : IRequestHandler<CreateSaleCommand, SaleResult>
{
    private readonly ISaleRepository _repository;
    private readonly ISaleEventPublisher _eventPublisher;

    public CreateSaleHandler(ISaleRepository repository, ISaleEventPublisher eventPublisher)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
    }

    public async Task<SaleResult> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        await new CreateSaleValidator().ValidateAndThrowAsync(request, cancellationToken);
        var saleNumber = request.SaleNumber.Trim();
        if (await _repository.SaleNumberExistsAsync(saleNumber, cancellationToken: cancellationToken))
            throw new InvalidOperationException($"Sale number '{saleNumber}' already exists");

        var sale = SaleFactory.Create(request);
        await _repository.CreateAsync(sale, cancellationToken);
        await _eventPublisher.PublishAsync(
            new SaleCreatedEvent(sale.Id, sale.SaleNumber, DateTime.UtcNow), cancellationToken);
        return SaleResult.FromEntity(sale);
    }
}
