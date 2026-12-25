using DomainLayer.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entity
{
    public class OrderItem:BaseEntity
    {
        public int Quantity { get; set; }
         
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
        public string? PictureUrl { get; set; } //null!;
        public CoffeeVariant CoffeeVariant { get; set; } 
        public CoffeeWeight CoffeeWeight { get; set; }
        public decimal PriceVariant { get; set; } = 0;


        [ForeignKey(nameof(Order))]
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;



        [ForeignKey(nameof(Product))]
        public Guid? ProductId { get; set; }
        public Product? Product  { get; set; }


    }
}
