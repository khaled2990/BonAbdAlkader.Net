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
    public class ProudectConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Price)
                   .HasPrecision(18, 2);



            builder.HasOne(p=>p.Category)
                   .WithMany(c=>c.Products)
                   .HasForeignKey(p=>p.CategoryId)
                   .OnDelete(DeleteBehavior.Cascade);




        }
    }
}
