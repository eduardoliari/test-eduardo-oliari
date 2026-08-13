using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Repositories;

public class SalePage
{
    public IReadOnlyCollection<Sale> Items { get; set; } = [];
    public int TotalItems { get; set; }
}
