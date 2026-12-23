using SmartCoffeePos.Core.Domain;

namespace SmartCoffeePos.Tests.Domain;

public sealed class RefundServiceTests
{
    [Fact]
    public void ProcessRefund_FullRefund_CancelsOrderAndReversesBonuses()
    {
        var order = new Order("ord-1");
        order.AddItem("espresso", 1, 100m);
        order.MarkPaid();

        var account = new LoyaltyAccount("cust-1", balancePoints: 100m, earnRatePercent: 5m, maxRedeemSharePercent: 50m);
        var service = new RefundService();

        var result = service.ProcessRefund(
            order,
            paidTotal: 100m,
            refundAmount: 100m,
            loyaltyAccount: account,
            earnedPoints: 10m,
            redeemedPoints: 20m);

        Assert.Equal(100m, result.RefundedAmount);
        Assert.Equal(10m, result.ReversedEarnedPoints);
        Assert.Equal(20m, result.RestoredRedeemedPoints);
        Assert.Equal(OrderStatus.Cancelled, result.UpdatedStatus);
        Assert.Equal(110m, account.BalancePoints);
    }

    [Fact]
    public void ProcessRefund_PartialRefund_RoundsWithBankersRounding()
    {
        var order = new Order("ord-2");
        order.AddItem("latte", 1, 300m);
        order.MarkPaid();

        var service = new RefundService();
        var result = service.ProcessRefund(
            order,
            paidTotal: 300m,
            refundAmount: 100m,
            earnedPoints: 10.005m,
            redeemedPoints: 0m);

        Assert.Equal(100m, result.RefundedAmount);
        Assert.Equal(3.34m, result.ReversedEarnedPoints);
        Assert.Equal(OrderStatus.Paid, result.UpdatedStatus);
    }

    [Fact]
    public void ProcessRefund_DraftOrder_Throws()
    {
        var order = new Order("ord-3");
        var service = new RefundService();

        Assert.Throws<InvalidOperationException>(() =>
            service.ProcessRefund(order, paidTotal: 100m, refundAmount: 50m));
    }
}
