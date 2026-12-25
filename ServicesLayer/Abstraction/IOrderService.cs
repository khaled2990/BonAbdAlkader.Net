using DomainLayer.Dto.Orders;
using DomainLayer.Enum;
using ServicesLayer.Dto.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Abstraction
{
    public interface IOrderService
    {
        Task AddOrder(bool IsUser ,string userId, CreateOrder createOrder);
        Task<IEnumerable<OrderDto>> GetAllOrders();
        Task<OrderDto> GetOrderById(Guid id);
        Task<IEnumerable<OrderDto>> GetOrdersByUserId(bool IsUser,string id);
        Task UpdateOrderStatus(Guid id, OrderStatus orderStatus);

    } 
}
