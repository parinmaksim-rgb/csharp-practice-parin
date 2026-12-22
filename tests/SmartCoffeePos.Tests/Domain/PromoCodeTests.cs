using SmartCoffeePos.Core.Domain;

namespace SmartCoffeePos.Tests.Domain;

public sealed class PromoCodeTests
{
    [Fact]
    public void Constructor_NormalizesCodeAndRoundsValues()
    {
        var expiresAt = new DateTimeOffset(2026, 12, 31, 23, 59, 59, TimeSpan.Zero);
        var promo = new PromoCode("  save10 ", PromoDiscountType.Percent, 10.005m, expiresAt, 100.005m);

        Assert.Equal("SAVE10", promo.Code);
        Assert.Equal(10.00m, promo.Value);
        Assert.Equal(100.00m, promo.MinSubtotal);
    }

    [Fact]
    public void IsActive_RespectsTimeProviderExpirationAndFlag()
    {
        var expiresAt = new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);
        var promo = new PromoCode("COFFEE20", PromoDiscountType.Fixed, 20m, expiresAt);

        Assert.True(promo.IsActive(expiresAt));
        Assert.False(promo.IsActive(expiresAt.AddSeconds(1)));

        var inactive = new PromoCode("OFF", PromoDiscountType.Fixed, 20m, expiresAt.AddDays(1), isActive: false);
        Assert.False(inactive.IsActive(expiresAt));
    }

    [Fact]
    public void CalculateDiscount_AppliesMinSubtotalAndCapsAtSubtotal()
    {
        var expiresAt = new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero);
        var fixedPromo = new PromoCode("FLAT500", PromoDiscountType.Fixed, 500m, expiresAt, minSubtotal: 100m);

        Assert.Equal(0m, fixedPromo.CalculateDiscount(99.99m));
        Assert.Equal(150.00m, fixedPromo.CalculateDiscount(150.00m));
    }
}
