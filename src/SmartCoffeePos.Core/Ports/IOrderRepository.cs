using SmartCoffeePos.Core.Domain;

namespace SmartCoffeePos.Core.Ports;

public interface IOrderRepository
{
    IReadOnlyList<Order> LoadAll();
    void SaveAll(IReadOnlyList<Order> orders);
}
