using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.ListSales;

public class ListSalesValidator : AbstractValidator<ListSalesQuery>
{
    public ListSalesValidator()
    {
        RuleFor(query => query.Page).GreaterThan(0);
        RuleFor(query => query.Size).InclusiveBetween(1, 100);
        RuleFor(query => query)
            .Must(query => query.MinimumDate is null || query.MaximumDate is null ||
                (query.MaximumDateExclusive
                    ? query.MinimumDate < query.MaximumDate
                    : query.MinimumDate <= query.MaximumDate))
            .WithMessage("Minimum date cannot be greater than maximum date");
        RuleFor(query => query)
            .Must(query => query.MinimumTotal is null || query.MaximumTotal is null || query.MinimumTotal <= query.MaximumTotal)
            .WithMessage("Minimum total cannot be greater than maximum total");
        RuleFor(query => query.MinimumTotal).GreaterThanOrEqualTo(0).When(query => query.MinimumTotal.HasValue);
        RuleFor(query => query.MaximumTotal).GreaterThanOrEqualTo(0).When(query => query.MaximumTotal.HasValue);
    }
}
