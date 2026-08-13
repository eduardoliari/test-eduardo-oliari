using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales;

public abstract class SaleCommandValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : ISaleCommand
{
    protected SaleCommandValidator()
    {
        RuleFor(command => command.SaleNumber).NotEmpty().MaximumLength(50);
        RuleFor(command => command.SaleDate).NotEmpty();
        RuleFor(command => command.CustomerId).GreaterThan(0);
        RuleFor(command => command.CustomerName).NotEmpty().MaximumLength(150);
        RuleFor(command => command.BranchId).GreaterThan(0);
        RuleFor(command => command.BranchName).NotEmpty().MaximumLength(150);
        RuleFor(command => command.Items).NotNull().NotEmpty();
        RuleFor(command => command.Items)
            .Must(values => values is not null && values.All(value => value.ProductId > 0))
            .WithMessage("Every product ID is required")
            .Must(values => values is not null && values.All(value => !string.IsNullOrWhiteSpace(value.ProductName) && value.ProductName.Trim().Length <= 150))
            .WithMessage("Every product name is required and cannot exceed 150 characters")
            .Must(values => values is not null && values.All(value => value.Quantity is >= 1 and <= 20))
            .WithMessage("Every product quantity must be between 1 and 20")
            .Must(values => values is not null && values.All(value => value.UnitPrice > 0))
            .WithMessage("Every unit price must be greater than zero")
            .Must(values => values is not null && values.All(value =>
                decimal.Round(value.UnitPrice, 2) == value.UnitPrice && value.UnitPrice <= 9999999999999999.99m))
            .WithMessage("Every unit price must fit an 18-digit monetary value with at most two decimal places")
            .Must(values => values is not null && values.Select(value => value.ProductId).Distinct().Count() == values.Count)
            .WithMessage("A product can only appear once in a sale");
    }
}
