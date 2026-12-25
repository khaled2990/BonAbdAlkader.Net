using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Dto.Delivery
{
    public class DeliveryDto
    {
        public Guid Id { get; set; }
        public string AreaSpace { get; set; } = null!;
        public decimal Price { get; set; }
    }
}
