using DomainLayer.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Dto.Basket
{
    public class BasketItemDto
    {
        public Guid ProuctId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; }=null!;
        [Range(1,100)]
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public CoffeeVariant CoffeeVariant { get; set; }
        public CoffeeWeight CoffeeWeight { get; set; } 
    }
}
