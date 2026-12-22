namespace SmartCoffeePos.Core.Domain;

public sealed class LoyaltyAccount
{
    public LoyaltyAccount(
        string customerId,
        decimal balancePoints,
        decimal earnRatePercent = 5m,
        decimal maxRedeemSharePercent = 50m)
    {
        if (string.IsNullOrWhiteSpace(customerId))
            throw new ArgumentException("CustomerId is required.", nameof(customerId));
        if (balancePoints < 0m)
            throw new ArgumentOutOfRangeException(nameof(balancePoints));
        if (earnRatePercent < 0m || earnRatePercent > 100m)
            throw new ArgumentOutOfRangeException(nameof(earnRatePercent));
        if (maxRedeemSharePercent < 0m || maxRedeemSharePercent > 100m)
            throw new ArgumentOutOfRangeException(nameof(maxRedeemSharePercent));

        CustomerId = customerId.Trim();
        BalancePoints = decimal.Round(balancePoints, 2, MidpointRounding.ToEven);
        EarnRatePercent = decimal.Round(earnRatePercent, 2, MidpointRounding.ToEven);
        MaxRedeemSharePercent = decimal.Round(maxRedeemSharePercent, 2, MidpointRounding.ToEven);
    }

    public string CustomerId { get; }
    public decimal BalancePoints { get; private set; }
    public decimal EarnRatePercent { get; }
    public decimal MaxRedeemSharePercent { get; }

    public decimal CalculateRedeemable(decimal payableAmount, decimal requestedPoints)
    {
        if (payableAmount <= 0m || requestedPoints <= 0m || BalancePoints <= 0m)
            return 0m;

        var maxByShare = payableAmount * (MaxRedeemSharePercent / 100m);
        var redeemable = Math.Min(BalancePoints, Math.Min(requestedPoints, maxByShare));
        return decimal.Round(Math.Max(0m, redeemable), 2, MidpointRounding.ToEven);
    }

    public decimal CalculateEarned(decimal finalPaidAmount)
    {
        if (finalPaidAmount <= 0m || EarnRatePercent <= 0m)
            return 0m;

        var earned = finalPaidAmount * (EarnRatePercent / 100m);
        return decimal.Round(Math.Max(0m, earned), 2, MidpointRounding.ToEven);
    }

    public void ApplyRedemptionAndEarn(decimal redeemedPoints, decimal earnedPoints)
    {
        var roundedRedeem = decimal.Round(redeemedPoints, 2, MidpointRounding.ToEven);
        var roundedEarn = decimal.Round(earnedPoints, 2, MidpointRounding.ToEven);

        if (roundedRedeem < 0m)
            throw new ArgumentOutOfRangeException(nameof(redeemedPoints));
        if (roundedEarn < 0m)
            throw new ArgumentOutOfRangeException(nameof(earnedPoints));
        if (roundedRedeem > BalancePoints)
            throw new InvalidOperationException("Insufficient loyalty balance.");

        BalancePoints = decimal.Round(BalancePoints - roundedRedeem + roundedEarn, 2, MidpointRounding.ToEven);
    }
}
