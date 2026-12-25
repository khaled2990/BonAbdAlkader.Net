using DomainLayer.Entity;
using DomainLayer.Enum;


namespace DomainLayer.Contract
{
    public interface IOrderRepository
    {
        Task AddOrder(Order order,  Guid deliveryId);
        Task UpdateOrderStatus(Order order,OrderStatus orderStatus);
        Task<IEnumerable<Order>> GetAllOrders();
        Task<Order?> GetOrder(Guid id);
        Task<IEnumerable<Order>> GetOrdersByUserId(bool IsUser, string  userId);

    }
}
