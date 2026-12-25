using DomainLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Service.Specifications
{
    public class BeanSpecification:BaseSpecifications<BeanType>
    {
        public BeanSpecification()
        {
        }
        public BeanSpecification(Guid id)
        {
            AddCriteria(b=>b.Id == id);
        }
    }
}
