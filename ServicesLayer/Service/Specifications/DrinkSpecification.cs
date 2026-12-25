using DomainLayer.Contract;
using DomainLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Service.Specifications
{
    public class DrinkSpecification:BaseSpecifications<Drink>
    {
        public DrinkSpecification() { }
        public DrinkSpecification(Guid id)
        {
            AddCriteria(x => x.Id == id);
        }
    }
}
