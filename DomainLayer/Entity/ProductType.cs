using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entity
{
    public class ProductType:BaseEntity
    {

        [ForeignKey(nameof(Product))]
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;


        [ForeignKey(nameof(BeanType))]
        public Guid BeanTypeId { get; set; }
        public BeanType BeanType { get; set; } = null!;

    }



}
