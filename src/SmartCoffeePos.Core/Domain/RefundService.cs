namespace SmartCoffeePos.Core.Domain;

public sealed record RefundResult(
    decimal RefundedAmount,
    decimal ReversedEarnedPoints,
    decimal RestoredRedeemedPoints,
    OrderStatus UpdatedStatus);

public sealed class RefundService
{
    private readonly TimeProvider _timeProvider;

    public RefundService(TimeProvider? timeProvider = null)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public RefundResult ProcessRefund(
        Order order,
        decimal paidTotal,
        decimal refundAmount,
        LoyaltyAccount? loyaltyAccount = null,
        decimal earnedPoints = 0m,
        decimal redeemedPoints = 0m)
    {
        if (order.Status != OrderStatus.Paid && order.Status != OrderStatus.Issued)
        {
            throw new InvalidOperationException("Refund is only allowed for paid or issued orders.");
        }

        if (refundAmount <= 0m || refundAmount > paidTotal)
        {
            throw new ArgumentOutOfRangeException(nameof(refundAmount));
        }

        var roundedPaid = RoundMoney(paidTotal);
        var roundedRefund = RoundMoney(refundAmount);
        var ratio = roundedPaid == 0m ? 0m : roundedRefund / roundedPaid;

        var reversedEarned = RoundMoney(earnedPoints * ratio);
        var restoredRedeemed = RoundMoney(redeemedPoints * ratio);

        if (loyaltyAccount is not null)
        {
            var delta = restoredRedeemed - reversedEarned;
            if (delta >= 0m)
            {
                loyaltyAccount.ApplyRedemptionAndEarn(0m, delta);
            }
            else
            {
                var toDeduct = Math.Min(loyaltyAccount.BalancePoints, Math.Abs(delta));
                loyaltyAccount.ApplyRedemptionAndEarn(toDeduct, 0m);
            }
        }

        if (roundedRefund == roundedPaid)
        {
            order.Cancel();
        }

        _ = _timeProvider.GetUtcNow();

        return new RefundResult(
            roundedRefund,
            reversedEarned,
            restoredRedeemed,
            order.Status);
    }

    private static decimal RoundMoney(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.ToEven);
    }
}
