using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Exceptions;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly DefaultContext _context;

    public SaleRepository(DefaultContext context) => _context = context;

    public async Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _context.Sales.AddAsync(sale, cancellationToken);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            throw new InvalidOperationException($"Sale number '{sale.SaleNumber}' already exists", exception);
        }
        return sale;
    }

    public Task<Sale?> GetByIdAsync(int id, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Sales.Include(sale => sale.Items).AsQueryable();
        if (!tracking)
            query = query.AsNoTracking();
        return query.SingleOrDefaultAsync(sale => sale.Id == id, cancellationToken);
    }

    public Task<bool> SaleNumberExistsAsync(
        string saleNumber,
        int? excludingId = null,
        CancellationToken cancellationToken = default) =>
        _context.Sales.AnyAsync(
            sale => sale.SaleNumber == saleNumber && (!excludingId.HasValue || sale.Id != excludingId.Value),
            cancellationToken);

    public async Task<SalePage> ListAsync(SaleQuery query, CancellationToken cancellationToken = default)
    {
        var sales = _context.Sales.AsNoTracking().AsSplitQuery().Include(sale => sale.Items).AsQueryable();

        sales = ApplyTextFilter(sales, query.SaleNumber, sale => sale.SaleNumber);
        sales = ApplyTextFilter(sales, query.CustomerName, sale => sale.CustomerName);
        sales = ApplyTextFilter(sales, query.BranchName, sale => sale.BranchName);
        if (query.IsCancelled.HasValue)
            sales = sales.Where(sale => sale.IsCancelled == query.IsCancelled.Value);
        if (query.MinimumDate.HasValue)
            sales = sales.Where(sale => sale.SaleDate >= query.MinimumDate.Value);
        if (query.MaximumDate.HasValue)
            sales = query.MaximumDateExclusive
                ? sales.Where(sale => sale.SaleDate < query.MaximumDate.Value)
                : sales.Where(sale => sale.SaleDate <= query.MaximumDate.Value);
        if (query.MinimumTotal.HasValue)
            sales = sales.Where(sale => sale.TotalAmount >= query.MinimumTotal.Value);
        if (query.MaximumTotal.HasValue)
            sales = sales.Where(sale => sale.TotalAmount <= query.MaximumTotal.Value);

        var totalItems = await sales.CountAsync(cancellationToken);
        var items = await ApplyOrdering(sales, query.Order)
            .Skip((query.Page - 1) * query.Size)
            .Take(query.Size)
            .ToListAsync(cancellationToken);
        return new SalePage { Items = items, TotalItems = totalItems };
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyException(
                "The sale was changed by another request. Reload it and try again",
                exception);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            throw new InvalidOperationException("The sale conflicts with an existing record", exception);
        }
    }

    private static IQueryable<Sale> ApplyTextFilter(
        IQueryable<Sale> query,
        string? filter,
        System.Linq.Expressions.Expression<Func<Sale, string>> selector)
    {
        if (string.IsNullOrWhiteSpace(filter))
            return query;

        var value = filter.Trim();
        var startsWithWildcard = value.StartsWith('*');
        var endsWithWildcard = value.EndsWith('*');
        value = value.Trim('*').ToLower();
        if (string.IsNullOrEmpty(value))
            return query;

        var parameter = selector.Parameters[0];
        var lowered = System.Linq.Expressions.Expression.Call(selector.Body, nameof(string.ToLower), Type.EmptyTypes);
        var constant = System.Linq.Expressions.Expression.Constant(value);
        var method = startsWithWildcard && endsWithWildcard
            ? nameof(string.Contains)
            : startsWithWildcard
                ? nameof(string.EndsWith)
                : endsWithWildcard
                    ? nameof(string.StartsWith)
                    : nameof(string.Equals);
        var body = System.Linq.Expressions.Expression.Call(lowered, method, Type.EmptyTypes, constant);
        return query.Where(System.Linq.Expressions.Expression.Lambda<Func<Sale, bool>>(body, parameter));
    }

    private static IOrderedQueryable<Sale> ApplyOrdering(IQueryable<Sale> query, string? order)
    {
        IOrderedQueryable<Sale>? ordered = null;
        var clauses = string.IsNullOrWhiteSpace(order)
            ? ["saleDate desc"]
            : order.Trim().Trim('"').Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (clauses.Length == 0)
            clauses = ["saleDate desc"];

        foreach (var clause in clauses)
        {
            var parts = clause.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 2 || parts.Length == 2 &&
                !parts[1].Equals("asc", StringComparison.OrdinalIgnoreCase) &&
                !parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Invalid order clause '{clause}'");
            var descending = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);
            ordered = parts[0].ToLowerInvariant() switch
            {
                "id" => ApplyOrder(query, ordered, sale => sale.Id, descending),
                "salenumber" => ApplyOrder(query, ordered, sale => sale.SaleNumber, descending),
                "saledate" => ApplyOrder(query, ordered, sale => sale.SaleDate, descending),
                "customername" => ApplyOrder(query, ordered, sale => sale.CustomerName, descending),
                "branchname" => ApplyOrder(query, ordered, sale => sale.BranchName, descending),
                "totalamount" => ApplyOrder(query, ordered, sale => sale.TotalAmount, descending),
                "iscancelled" => ApplyOrder(query, ordered, sale => sale.IsCancelled, descending),
                _ => throw new ArgumentException($"Unsupported order field '{parts[0]}'")
            };
        }

        return ordered!.ThenBy(sale => sale.Id);
    }

    private static IOrderedQueryable<Sale> ApplyOrder<TKey>(
        IQueryable<Sale> query,
        IOrderedQueryable<Sale>? ordered,
        System.Linq.Expressions.Expression<Func<Sale, TKey>> keySelector,
        bool descending) => ordered is null
            ? descending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector)
            : descending ? ordered.ThenByDescending(keySelector) : ordered.ThenBy(keySelector);

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
