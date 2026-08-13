using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

public class UpdateSaleValidator : SaleCommandValidator<UpdateSaleCommand>
{
    public UpdateSaleValidator() => RuleFor(command => command.Id).GreaterThan(0);
}
