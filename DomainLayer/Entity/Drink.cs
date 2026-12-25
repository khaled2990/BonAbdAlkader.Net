using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entity
{
    public class Drink:BaseEntity
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
    }
}
