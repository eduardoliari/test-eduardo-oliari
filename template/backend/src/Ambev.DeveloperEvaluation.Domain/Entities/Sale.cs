namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class Sale
{
    private readonly List<SaleItem> _items = [];

    private Sale()
    {
    }

    public Sale(SaleDetails details)
    {
        SetDetails(details);
        ReplaceItems(details.Items);
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string SaleNumber { get; private set; } = string.Empty;
    public DateTime SaleDate { get; private set; }
    public int CustomerId { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public int BranchId { get; private set; }
    public string BranchName { get; private set; } = string.Empty;
    public decimal TotalAmount { get; private set; }
    public bool IsCancelled { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public long Version { get; private set; } = 1;
    public IReadOnlyCollection<SaleItem> Items => _items.AsReadOnly();

    public void Update(SaleDetails details)
    {
        EnsureActive();
        SetDetails(details);
        ReplaceItems(details.Items);
        UpdatedAt = DateTime.UtcNow;
        Version++;
    }

    public bool Cancel()
    {
        if (IsCancelled)
            return false;

        IsCancelled = true;
        foreach (var item in _items)
            item.Cancel();

        UpdatedAt = DateTime.UtcNow;
        Version++;
        return true;
    }

    public bool CancelItem(int itemId)
    {
        EnsureActive();
        var item = _items.SingleOrDefault(candidate => candidate.Id == itemId)
            ?? throw new KeyNotFoundException($"Sale item with ID {itemId} was not found");

        if (!item.Cancel())
            return false;

        RecalculateTotal();
        UpdatedAt = DateTime.UtcNow;
        Version++;
        return true;
    }

    private void SetDetails(SaleDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        SaleNumber = Required(details.SaleNumber, nameof(details.SaleNumber), 50);
        SaleDate = details.SaleDate == default
            ? throw new DomainException("Sale date is required")
            : details.SaleDate.Kind switch
            {
                DateTimeKind.Utc => details.SaleDate,
                DateTimeKind.Local => details.SaleDate.ToUniversalTime(),
                _ => DateTime.SpecifyKind(details.SaleDate, DateTimeKind.Utc)
            };
        CustomerId = details.CustomerId <= 0
            ? throw new DomainException("Customer ID is required")
            : details.CustomerId;
        CustomerName = Required(details.CustomerName, nameof(details.CustomerName), 150);
        BranchId = details.BranchId <= 0
            ? throw new DomainException("Branch ID is required")
            : details.BranchId;
        BranchName = Required(details.BranchName, nameof(details.BranchName), 150);
    }

    private void ReplaceItems(IEnumerable<SaleItem> items)
    {
        var replacement = items?.ToList() ?? throw new DomainException("Sale items are required");
        if (replacement.Count == 0)
            throw new DomainException("A sale must contain at least one item");
        if (replacement.GroupBy(item => item.ProductId).Any(group => group.Count() > 1))
            throw new DomainException("A product can only appear once in a sale");

        _items.Clear();
        _items.AddRange(replacement);
        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        TotalAmount = _items.Where(item => !item.IsCancelled).Sum(item => item.TotalAmount);
    }

    private void EnsureActive()
    {
        if (IsCancelled)
            throw new DomainException("A cancelled sale cannot be changed");
    }

    private static string Required(string value, string field, int maximumLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
            throw new DomainException($"{field} is required");
        if (normalized.Length > maximumLength)
            throw new DomainException($"{field} cannot exceed {maximumLength} characters");
        return normalized;
    }
}
