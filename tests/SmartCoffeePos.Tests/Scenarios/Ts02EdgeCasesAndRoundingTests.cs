using SmartCoffeePos.Core.Domain;
using SmartCoffeePos.Core.Services;

namespace SmartCoffeePos.Tests.Scenarios;

public sealed class Ts02EdgeCasesAndRoundingTests
{
    private sealed class FakeTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public FakeTimeProvider(DateTimeOffset now) => _now = now;
        public override DateTimeOffset GetUtcNow() => _now;
    }

    [Fact]
    public void ExpiredPromoAndInvalidOrderTransitions_AreRejectedAndRoundedToEven()
    {
        var now = new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);
        var clock = new FakeTimeProvider(now);

        var expiredPromo = new PromoCode("OLD50", PromoDiscountType.Fixed, 50m, now.AddMinutes(-1));
        Assert.False(expiredPromo.IsActive(now));

        var order = new Order(Guid.NewGuid());
        Assert.Throws<InvalidOperationException>(() => order.Confirm());

        order.AddItem(new OrderItem("coffee-1", "Espresso", "Coffee", 1.005m, 1));
        Assert.Equal(1.00m, order.Items[0].UnitPrice);

        var engine = new PricingEngine(clock);
        var result = engine.Calculate(order, promo: expiredPromo);

        Assert.Equal(0.00m, result.PromoDiscount);
        Assert.Equal(1.00m, result.FinalTotal);
    }
}
