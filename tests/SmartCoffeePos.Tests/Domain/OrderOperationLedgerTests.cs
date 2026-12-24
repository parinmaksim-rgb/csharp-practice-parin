using SmartCoffeePos.Core.Domain;

namespace SmartCoffeePos.Tests.Domain;

public sealed class OrderOperationLedgerTests
{
    [Fact]
    public void RecordAndCalculateNetTotal_AppliesBankersRoundingAndExcludesStatusEvents()
    {
        var ledger = new OrderOperationLedger();
        ledger.Record(OrderOperationKind.ItemAdded, 100.005m, "espresso");
        ledger.Record(OrderOperationKind.DiscountApplied, 10m, "promo");
        ledger.Record(OrderOperationKind.Paid, 90m, "card");
        ledger.Record(OrderOperationKind.Refunded, 20m, "partial");
        ledger.Record(OrderOperationKind.Cancelled, 0m, "noop");

        var net = ledger.CalculateNetTotal();
        var report = ledger.BuildOrderReport("ord-7", OrderStatus.Paid);

        Assert.Equal(70.00m, net);
        Assert.Contains("REPORT ORDER: ord-7", report);
        Assert.Contains("OPERATIONS: 5", report);
        Assert.Contains("NET_TOTAL: 70.00", report);
    }

    [Fact]
    public void Record_EmptyDetails_Throws()
    {
        var ledger = new OrderOperationLedger();

        Assert.Throws<ArgumentException>(() => ledger.Record(OrderOperationKind.ItemAdded, 50m, "   "));
    }

    [Fact]
    public void CalculateNetTotal_RefundExceedingSubtotal_ClampsToZero()
    {
        var ledger = new OrderOperationLedger();
        ledger.Record(OrderOperationKind.ItemAdded, 100m, "latte");
        ledger.Record(OrderOperationKind.Refunded, 250m, "over-refund");

        Assert.Equal(0m, ledger.CalculateNetTotal());
    }
}
