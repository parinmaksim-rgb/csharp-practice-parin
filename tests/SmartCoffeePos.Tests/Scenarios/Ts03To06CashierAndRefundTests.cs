using SmartCoffeePos.App;
using SmartCoffeePos.Core.Domain;

namespace SmartCoffeePos.Tests.Scenarios;

public sealed class Ts03To06CashierAndRefundTests
{
    [Fact]
    public void Ts03_CashierCheckoutWithDiscountAndReceipt_MatchesExpectedLines()
    {
        var runner = new CashierScenarioRunner();
        var request = new CashierScenarioRequest(
            OrderId: "ord-ts03",
            Items: [("espresso", 2, 120m)],
            DiscountAmount: 40m,
            PaidAmount: 200m,
            RefundAmount: 0m);

        var receipt = runner.ExecuteAndRenderReceipt(request);

        Assert.Contains("ORDER: ord-ts03", receipt);
        Assert.Contains("SUBTOTAL: 240.00", receipt);
        Assert.Contains("DISCOUNT: 40.00", receipt);
        Assert.Contains("PAYABLE: 200.00", receipt);
        Assert.Contains("PAID: 200.00", receipt);
        Assert.Contains("STATUS: Paid", receipt);
    }

    [Fact]
    public void Ts04_FullRefundInCashierFlow_CancelsOrderAndRestoresBalance()
    {
        var account = new LoyaltyAccount("cust-ts04", balancePoints: 50m, earnRatePercent: 5m, maxRedeemSharePercent: 50m);
        var runner = new CashierScenarioRunner();
        var request = new CashierScenarioRequest(
            OrderId: "ord-ts04",
            Items: [("latte", 1, 250m)],
            DiscountAmount: 0m,
            PaidAmount: 250m,
            RefundAmount: 250m,
            LoyaltyAccount: account,
            EarnedPoints: 12.5m,
            RedeemedPoints: 25m);

        var receipt = runner.ExecuteAndRenderReceipt(request);

        Assert.Contains("REFUND: 250.00", receipt);
        Assert.Contains("STATUS: Cancelled", receipt);
        Assert.Equal(62.5m, account.BalancePoints);
    }

    [Fact]
    public void Ts05_PartialRefundInCashierFlow_KeepsOrderPaid()
    {
        var runner = new CashierScenarioRunner();
        var request = new CashierScenarioRequest(
            OrderId: "ord-ts05",
            Items: [("cappuccino", 2, 150m)],
            DiscountAmount: 0m,
            PaidAmount: 300m,
            RefundAmount: 100m,
            EarnedPoints: 10m,
            RedeemedPoints: 0m);

        var receipt = runner.ExecuteAndRenderReceipt(request);

        Assert.Contains("REFUND: 100.00", receipt);
        Assert.Contains("STATUS: Paid", receipt);
    }

    [Fact]
    public void Ts06_RefundExceedingPaidAmount_Throws()
    {
        var runner = new CashierScenarioRunner();
        var request = new CashierScenarioRequest(
            OrderId: "ord-ts06",
            Items: [("americano", 1, 100m)],
            DiscountAmount: 0m,
            PaidAmount: 100m,
            RefundAmount: 150m);

        Assert.Throws<ArgumentOutOfRangeException>(() => runner.ExecuteAndRenderReceipt(request));
    }
}
