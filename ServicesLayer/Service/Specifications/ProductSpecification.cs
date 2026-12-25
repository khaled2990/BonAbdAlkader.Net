using DomainLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Service.Specifications
{
    public class ProductSpecification:BaseSpecifications<Product>
    {
        public ProductSpecification() 
        { 
          AddInclude(p=>p.ProductTypes);
          AddInclude(p=>p.Category);
        
        }
        public ProductSpecification(Guid id) 
        { 
            AddCriteria(p=>p.Id==id);
            AddInclude(p=>p.ProductTypes);
            AddInclude(p=>p.Category);
        }
    }
}
