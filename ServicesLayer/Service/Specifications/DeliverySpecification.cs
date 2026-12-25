using DomainLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Service.Specifications
{
    public class DeliverySpecification:BaseSpecifications<DeliveryMethod>
    {
        public DeliverySpecification() { }
        public DeliverySpecification(Guid id)
        {
            AddCriteria(x => x.Id == id);
        }
    }
}
