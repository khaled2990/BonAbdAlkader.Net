using DomainLayer.Dto.Orders;
using DomainLayer.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Dto.Orders
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        [Phone]
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public decimal DeliveryPrice { get; set; }
        public string AreaSpace { get; set; } = null!;

        public decimal SubTotal { get; set; }
        public decimal Total { get; set; } = 0;
     
        public string? ProductDescription { get; set; }
        public string OrderStatus { get; set; } = null!;
        public List<OrderItemDto> orderItemDtos { get; set; } = [];

    }
}
