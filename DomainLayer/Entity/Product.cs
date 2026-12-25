using DomainLayer.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entity
{
    public class Product:BaseEntity
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal SpicedPrice { get; set; } = 0;
        public string PictureUrl { get; set; } = default!;
        public bool IsValid { get; set; } = true;

        [ForeignKey(nameof(Category))]
        public Guid CategoryId { get; set; } 
        public Category Category  { get; set; } = null!;


        public ICollection<ProductType> ProductTypes { get; set; } = [];

        public ICollection<OrderItem> OrderItems { get; set; } = [];
    }



}
