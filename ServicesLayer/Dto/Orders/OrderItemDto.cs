using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Dto.Orders
{
    public class OrderItemDto
    {
        public string ProductName { get; set; } = default!;
        public string? PictureUrl { get; set; } 
        public decimal Price { get; set; }
        public decimal PriceVariant { get; set; } = 0;
        public int Quantity { get; set; }
        public string CoffeeVariant { get; set; }=null!;
        public string CoffeeWeight { get; set; }=null!;

    }
} 
