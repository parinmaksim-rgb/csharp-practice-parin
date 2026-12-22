namespace SmartCoffeePos.Core.Domain;

public sealed class OrderItem
{
    public OrderItem(Guid id, string menuItemId, string name, string category, decimal unitPrice, int quantity)
    {
        if (string.IsNullOrWhiteSpace(menuItemId))
            throw new ArgumentException("MenuItemId is required.", nameof(menuItemId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category is required.", nameof(category));
        if (unitPrice < 0m)
            throw new ArgumentOutOfRangeException(nameof(unitPrice));
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        MenuItemId = menuItemId;
        Name = name;
        Category = category;
        UnitPrice = decimal.Round(unitPrice, 2, MidpointRounding.ToEven);
        Quantity = quantity;
    }

    public Guid Id { get; }
    public string MenuItemId { get; }
    public string Name { get; }
    public string Category { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; }

    public decimal LineSubtotal() =>
        decimal.Round(UnitPrice * Quantity, 2, MidpointRounding.ToEven);
}
