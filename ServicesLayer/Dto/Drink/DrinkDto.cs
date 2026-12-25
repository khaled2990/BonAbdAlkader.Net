using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Dto.Drink
{
    public class DrinkDto
    {
        public Guid Id {  get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
    }
}
