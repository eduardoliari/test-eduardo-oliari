using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;

public record CancelSaleItemCommand(int SaleId, int ItemId) : IRequest<SaleResult>;
