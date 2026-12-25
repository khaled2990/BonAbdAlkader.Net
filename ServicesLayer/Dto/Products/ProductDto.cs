using DomainLayer.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Dto.Products
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal SpicedPrice { get; set; } = 0;
        public string PictureUrl { get; set; } = default!;
        public bool IsValid { get; set; } = true;
        public Guid CategoryId { get; set; } 
        public string Category { get; set; } = null!;
        public  List<Guid> Beans { get; set; } = []; 
    }
}
