using SmartCoffeePos.Core.Domain;

namespace SmartCoffeePos.Core.Services;

public sealed record ComboRule(string Name, IReadOnlyList<string> RequiredCategories, decimal DiscountAmount);

public sealed record NthFreeRule(string Category, int NthItem);

public sealed record PricingResult(
    decimal Subtotal,
    decimal ComboDiscount,
    decimal NthFreeDiscount,
    decimal PromoDiscount,
    decimal LoyaltyRedeemed,
    decimal FinalTotal,
    decimal LoyaltyEarned);

public sealed class PricingEngine
{
    private readonly TimeProvider _clock;

    public PricingEngine(TimeProvider clock)
    {
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public PricingResult Calculate(
        Order order,
        IReadOnlyList<ComboRule>? combos = null,
        NthFreeRule? nthFree = null,
        PromoCode? promo = null,
        LoyaltyAccount? loyalty = null,
        decimal requestedLoyaltyPoints = 0m)
    {
        ArgumentNullException.ThrowIfNull(order);

        var subtotal = RoundMoney(order.Items.Sum(x => x.LineSubtotal()));

        var comboDiscount = CalculateComboDiscount(order.Items, combos);
        var nthFreeDiscount = CalculateNthFreeDiscount(order.Items, nthFree);

        var afterPromos = Math.Max(0m, RoundMoney(subtotal - comboDiscount - nthFreeDiscount));

        var promoDiscount = 0m;
        if (promo is not null && promo.IsActive(_clock.GetUtcNow()))
            promoDiscount = promo.CalculateDiscount(afterPromos);

        var afterPromo = Math.Max(0m, RoundMoney(afterPromos - promoDiscount));

        var loyaltyRedeemed = 0m;
        if (loyalty is not null && requestedLoyaltyPoints > 0m)
            loyaltyRedeemed = loyalty.CalculateRedeemable(afterPromo, requestedLoyaltyPoints);

        var finalTotal = Math.Max(0m, RoundMoney(afterPromo - loyaltyRedeemed));

        var loyaltyEarned = 0m;
        if (loyalty is not null)
            loyaltyEarned = loyalty.CalculateEarned(finalTotal);

        return new PricingResult(
            subtotal,
            comboDiscount,
            nthFreeDiscount,
            promoDiscount,
            loyaltyRedeemed,
            finalTotal,
            loyaltyEarned);
    }

    private static decimal CalculateComboDiscount(IReadOnlyList<OrderItem> items, IReadOnlyList<ComboRule>? combos)
    {
        if (combos is null || combos.Count == 0 || items.Count == 0)
            return 0m;

        var available = items
            .SelectMany(i => Enumerable.Repeat(i.Category, i.Quantity))
            .GroupBy(c => c, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

        var totalDiscount = 0m;

        foreach (var combo in combos)
        {
            while (true)
            {
                var matched = true;
                foreach (var req in combo.RequiredCategories)
                {
                    if (!available.TryGetValue(req, out var count) || count <= 0)
                    {
                        matched = false;
                        break;
                    }
                }

                if (!matched)
                    break;

                foreach (var req in combo.RequiredCategories)
                    available[req]--;

                totalDiscount = RoundMoney(totalDiscount + combo.DiscountAmount);
            }
        }

        return totalDiscount;
    }

    private static decimal CalculateNthFreeDiscount(IReadOnlyList<OrderItem> items, NthFreeRule? rule)
    {
        if (rule is null || rule.NthItem <= 1 || items.Count == 0)
            return 0m;

        var prices = items
            .Where(i => string.Equals(i.Category, rule.Category, StringComparison.OrdinalIgnoreCase))
            .SelectMany(i => Enumerable.Repeat(i.UnitPrice, i.Quantity))
            .OrderBy(p => p)
            .ToList();

        if (prices.Count < rule.NthItem)
            return 0m;

        var freeCount = prices.Count / rule.NthItem;
        return RoundMoney(prices.Take(freeCount).Sum());
    }

    private static decimal RoundMoney(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.ToEven);
}
