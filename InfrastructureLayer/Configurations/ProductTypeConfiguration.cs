using DomainLayer.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Configurations
{
    public class ProductTypeConfiguration : IEntityTypeConfiguration<ProductType>
    {
        public void Configure(EntityTypeBuilder<ProductType> builder)
        {
            builder.HasOne(pt=>pt.Product)
                   .WithMany(p=>p.ProductTypes)
                   .HasForeignKey(pt=>pt.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pt=>pt.BeanType)
                   .WithMany(bt=>bt.ProductTypes)
                   .HasForeignKey(pt=>pt.BeanTypeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(p => new { p.ProductId, p.BeanTypeId })
                .IsUnique();
                   
        }
    }
}
