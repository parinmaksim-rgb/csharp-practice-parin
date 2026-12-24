using System.Globalization;
using System.Text;

namespace SmartCoffeePos.Core.Domain;

public enum OrderOperationKind
{
    ItemAdded,
    DiscountApplied,
    Paid,
    Refunded,
    Cancelled
}

public sealed record OrderOperationEntry(
    DateTimeOffset TimestampUtc,
    OrderOperationKind Kind,
    decimal Amount,
    string Details);

public sealed class OrderOperationLedger
{
    private readonly List<OrderOperationEntry> _entries = [];
    private readonly TimeProvider _timeProvider;

    public OrderOperationLedger(TimeProvider? timeProvider = null)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public IReadOnlyList<OrderOperationEntry> Entries => _entries;

    public void Record(OrderOperationKind kind, decimal amount, string details)
    {
        if (string.IsNullOrWhiteSpace(details))
        {
            throw new ArgumentException("Details must not be empty.", nameof(details));
        }

        var roundedAmount = Math.Round(amount, 2, MidpointRounding.ToEven);
        _entries.Add(new OrderOperationEntry(_timeProvider.GetUtcNow(), kind, roundedAmount, details.Trim()));
    }

    public decimal CalculateNetTotal()
    {
        decimal total = 0m;
        foreach (var entry in _entries)
        {
            total += entry.Kind switch
            {
                OrderOperationKind.ItemAdded => entry.Amount,
                OrderOperationKind.DiscountApplied => -Math.Abs(entry.Amount),
                OrderOperationKind.Refunded => -Math.Abs(entry.Amount),
                _ => 0m
            };
        }

        return Math.Max(0m, Math.Round(total, 2, MidpointRounding.ToEven));
    }

    public string BuildOrderReport(string orderId, OrderStatus status)
    {
        var culture = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine($"REPORT ORDER: {orderId}");
        sb.AppendLine($"STATUS: {status}");
        sb.AppendLine($"OPERATIONS: {_entries.Count}");

        foreach (var entry in _entries)
        {
            sb.AppendLine(
                $"- {entry.TimestampUtc:yyyy-MM-ddTHH:mm:ssZ} | {entry.Kind} | {entry.Amount.ToString("0.00", culture)} | {entry.Details}");
        }

        sb.Append($"NET_TOTAL: {CalculateNetTotal().ToString("0.00", culture)}");
        return sb.ToString();
    }
}
