namespace SmartCoffeePos.Core.Domain;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];

    public Guid Id { get; init; } = Guid.NewGuid();
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;
    public IReadOnlyList<OrderItem> Items => _items;

    public void AddItem(string menuItemId, string name, string category, decimal unitPrice, int quantity)
    {
        EnsureEditable();
        var item = new OrderItem(Guid.NewGuid(), menuItemId, name, category, unitPrice, quantity);
        _items.Add(item);
    }

    public void RemoveItem(Guid itemId)
    {
        EnsureEditable();
        var removed = _items.RemoveAll(x => x.Id == itemId);
        if (removed == 0)
            throw new KeyNotFoundException($"Item {itemId} not found.");
    }

    public void Open()
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException($"Cannot open order from {Status}.");
        if (_items.Count == 0)
            throw new InvalidOperationException("Cannot open empty order.");
        Status = OrderStatus.Open;
    }

    public void MarkPaid()
    {
        if (Status != OrderStatus.Open)
            throw new InvalidOperationException($"Cannot pay order from {Status}.");
        if (_items.Count == 0)
            throw new InvalidOperationException("Cannot pay empty order.");
        Status = OrderStatus.Paid;
    }

    public void MarkIssued()
    {
        if (Status != OrderStatus.Paid)
            throw new InvalidOperationException($"Cannot issue order from {Status}.");
        Status = OrderStatus.Issued;
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Paid or OrderStatus.Issued)
            throw new InvalidOperationException($"Cannot cancel order from {Status}.");
        Status = OrderStatus.Cancelled;
    }

    private void EnsureEditable()
    {
        if (Status is not (OrderStatus.Draft or OrderStatus.Open))
            throw new InvalidOperationException($"Cannot modify items when status is {Status}.");
    }
}
