using System.Globalization;
using System.Text;
using SmartCoffeePos.Core.Domain;

namespace SmartCoffeePos.App;

public sealed record CashierScenarioRequest(
    string OrderId,
    IReadOnlyList<(string ItemId, int Quantity, decimal UnitPrice)> Items,
    decimal DiscountAmount,
    decimal PaidAmount,
    decimal RefundAmount,
    LoyaltyAccount? LoyaltyAccount = null,
    decimal EarnedPoints = 0m,
    decimal RedeemedPoints = 0m);

public sealed class CashierScenarioRunner
{
    private readonly RefundService _refundService;

    public CashierScenarioRunner(RefundService? refundService = null)
    {
        _refundService = refundService ?? new RefundService();
    }

    public string ExecuteAndRenderReceipt(CashierScenarioRequest request)
    {
        var order = new Order(request.OrderId);
        foreach (var (itemId, quantity, unitPrice) in request.Items)
        {
            order.AddItem(itemId, quantity, unitPrice);
        }

        order.MarkPaid();

        var subtotal = request.Items.Sum(x => x.Quantity * x.UnitPrice);
        var roundedDiscount = RoundMoney(request.DiscountAmount);
        var payable = Math.Max(0m, RoundMoney(subtotal - roundedDiscount));

        RefundResult? refund = null;
        if (request.RefundAmount > 0m)
        {
            refund = _refundService.ProcessRefund(
                order,
                paidTotal: request.PaidAmount,
                refundAmount: request.RefundAmount,
                loyaltyAccount: request.LoyaltyAccount,
                earnedPoints: request.EarnedPoints,
                redeemedPoints: request.RedeemedPoints);
        }

        var culture = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine($"ORDER: {order.Id}");
        sb.AppendLine($"SUBTOTAL: {RoundMoney(subtotal).ToString("0.00", culture)}");
        sb.AppendLine($"DISCOUNT: {roundedDiscount.ToString("0.00", culture)}");
        sb.AppendLine($"PAYABLE: {payable.ToString("0.00", culture)}");
        sb.AppendLine($"PAID: {RoundMoney(request.PaidAmount).ToString("0.00", culture)}");

        if (refund is not null)
        {
            sb.AppendLine($"REFUND: {refund.RefundedAmount.ToString("0.00", culture)}");
        }

        sb.Append($"STATUS: {order.Status}");
        return sb.ToString();
    }

    private static decimal RoundMoney(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.ToEven);
    }
}
