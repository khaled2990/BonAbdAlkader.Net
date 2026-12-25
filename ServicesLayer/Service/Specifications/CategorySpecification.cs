using DomainLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Service.Specifications
{
    public class CategorySpecification:BaseSpecifications<Category>
    {
        public CategorySpecification() {
        
        }
        public CategorySpecification(Guid id) {
            AddCriteria(c=>c.Id == id);
        }
    }
}
