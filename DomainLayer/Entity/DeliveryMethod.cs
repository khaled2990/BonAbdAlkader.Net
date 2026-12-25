using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entity
{
    public class DeliveryMethod:BaseEntity
    {
        public string AreaSpace { get; set; } = null!;
        public decimal Price { get; set; }

        public ICollection<Order> Orders { get; set; }= new HashSet<Order>();
    }
}
