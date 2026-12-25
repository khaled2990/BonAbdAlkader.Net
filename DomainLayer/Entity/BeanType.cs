using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entity
{
    public class BeanType:BaseEntity
    {
        public string Name { get; set; } = null!;
        public ICollection<ProductType> ProductTypes { get; set; } = [];

    }


}
