namespace SmartCoffeePos.Core.Domain;

public enum PromoDiscountType
{
    Fixed,
    Percent
}

public sealed class PromoCode
{
    public PromoCode(
        string code,
        PromoDiscountType discountType,
        decimal value,
        DateTimeOffset expiresAtUtc,
        decimal minSubtotal = 0m,
        bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code is required.", nameof(code));
        if (value < 0m)
            throw new ArgumentOutOfRangeException(nameof(value));
        if (discountType == PromoDiscountType.Percent && value > 100m)
            throw new ArgumentOutOfRangeException(nameof(value));
        if (minSubtotal < 0m)
            throw new ArgumentOutOfRangeException(nameof(minSubtotal));

        Code = code.Trim().ToUpperInvariant();
        DiscountType = discountType;
        Value = decimal.Round(value, 2, MidpointRounding.ToEven);
        ExpiresAtUtc = expiresAtUtc;
        MinSubtotal = decimal.Round(minSubtotal, 2, MidpointRounding.ToEven);
        IsActiveFlag = isActive;
    }

    public string Code { get; }
    public PromoDiscountType DiscountType { get; }
    public decimal Value { get; }
    public DateTimeOffset ExpiresAtUtc { get; }
    public decimal MinSubtotal { get; }
    public bool IsActiveFlag { get; }

    public bool IsActive(DateTimeOffset nowUtc) =>
        IsActiveFlag && nowUtc <= ExpiresAtUtc;

    public decimal CalculateDiscount(decimal subtotal)
    {
        if (subtotal <= 0m || subtotal < MinSubtotal)
            return 0m;

        var raw = DiscountType == PromoDiscountType.Fixed
            ? Value
            : subtotal * (Value / 100m);

        var clamped = Math.Min(subtotal, Math.Max(0m, raw));
        return decimal.Round(clamped, 2, MidpointRounding.ToEven);
    }
}
