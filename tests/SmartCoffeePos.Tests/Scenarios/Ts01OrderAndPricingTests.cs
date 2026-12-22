using SmartCoffeePos.Core.Domain;
using SmartCoffeePos.Core.Services;

namespace SmartCoffeePos.Tests.Scenarios;

public sealed class Ts01OrderAndPricingTests
{
    private sealed class FakeTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public FakeTimeProvider(DateTimeOffset now) => _now = now;
        public override DateTimeOffset GetUtcNow() => _now;
    }

    [Fact]
    public void OrderLifecycle_CombosNthFreePromoAndLoyalty_CalculatesExpectedTotal()
    {
        var now = new DateTimeOffset(2026, 12, 22, 9, 0, 0, TimeSpan.Zero);
        var clock = new FakeTimeProvider(now);

        var order = new Order(Guid.NewGuid());
        order.AddItem(new OrderItem("coffee-1", "Latte", "Coffee", 250m, 2));
        order.AddItem(new OrderItem("pastry-1", "Croissant", "Pastry", 180m, 1));
        order.Confirm();
        order.StartPreparation();

        var combos = new[]
        {
            new ComboRule("Morning Pair", new[] { "Coffee", "Pastry" }, 50m)
        };
        var nthFree = new NthFreeRule("Coffee", 2);
        var promo = new PromoCode("SAVE10", PromoDiscountType.Percent, 10m, now.AddDays(1), minSubtotal: 100m);
        var loyalty = new LoyaltyAccount("cust-1", balancePoints: 200m, earnRatePercent: 5m, maxRedeemSharePercent: 50m);

        var engine = new PricingEngine(clock);
        var result = engine.Calculate(order, combos, nthFree, promo, loyalty, requestedLoyaltyPoints: 150m);

        Assert.Equal(680.00m, result.Subtotal);
        Assert.Equal(50.00m, result.ComboDiscount);
        Assert.Equal(250.00m, result.NthFreeDiscount);
        Assert.Equal(38.00m, result.PromoDiscount);
        Assert.Equal(171.00m, result.LoyaltyRedeemed);
        Assert.Equal(171.00m, result.FinalTotal);
        Assert.Equal(8.55m, result.LoyaltyEarned);

        loyalty.ApplyRedemptionAndEarn(result.LoyaltyRedeemed, result.LoyaltyEarned);
        Assert.Equal(37.55m, loyalty.BalancePoints);

        order.MarkReady();
        order.MarkPaid();
        Assert.Equal(OrderStatus.Paid, order.Status);
    }
}
