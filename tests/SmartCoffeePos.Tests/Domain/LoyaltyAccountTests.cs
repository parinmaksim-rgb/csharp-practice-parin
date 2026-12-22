using SmartCoffeePos.Core.Domain;

namespace SmartCoffeePos.Tests.Domain;

public sealed class LoyaltyAccountTests
{
    [Fact]
    public void CalculateRedeemable_RespectsShareCapAndBalance()
    {
        var account = new LoyaltyAccount("cust-1", balancePoints: 200m, earnRatePercent: 5m, maxRedeemSharePercent: 50m);

        var redeemable = account.CalculateRedeemable(payableAmount: 300m, requestedPoints: 500m);

        Assert.Equal(150.00m, redeemable);
    }

    [Fact]
    public void ApplyRedemptionAndEarn_UpdatesBalanceWithRounding()
    {
        var account = new LoyaltyAccount("cust-1", balancePoints: 200m, earnRatePercent: 5m, maxRedeemSharePercent: 50m);
        var earned = account.CalculateEarned(171.00m);

        account.ApplyRedemptionAndEarn(100.00m, earned);

        Assert.Equal(8.55m, earned);
        Assert.Equal(108.55m, account.BalancePoints);
    }

    [Fact]
    public void ApplyRedemptionAndEarn_ThrowsWhenBalanceInsufficient()
    {
        var account = new LoyaltyAccount("cust-1", balancePoints: 50m);

        Assert.Throws<InvalidOperationException>(() => account.ApplyRedemptionAndEarn(60m, 0m));
    }
}
