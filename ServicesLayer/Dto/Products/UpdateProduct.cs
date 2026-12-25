using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Dto.Products
{
    public class UpdateProduct
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal SpicedPrice { get; set; } = 0;
        public IFormFile PictureUrl { get; set; } = default!;
        public bool IsValid { get; set; } = true;
        public Guid CategoryId { get; set; }
        public List<Guid> BeanTypeId { get; set; } = []; 
    }
}
