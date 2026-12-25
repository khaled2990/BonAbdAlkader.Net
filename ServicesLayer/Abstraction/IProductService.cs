using DomainLayer.Contract;
using DomainLayer.Entity;
using ServicesLayer.Dto.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Abstraction
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProducts();
        Task<ProductDto?> GetProductById(Guid id);
        Task AddProduct(CreateProductDto createProductDto);
        Task UpdateProduct(UpdateProduct updateProductDto);
        Task DeleteProduct(Guid id);
    }
}
