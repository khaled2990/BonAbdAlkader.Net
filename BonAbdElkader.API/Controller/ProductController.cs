using ServicesLayer.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Service;
using ServicesLayer.Service.Specifications;
using ServicesLayer.Dto.Products;

namespace BinAbdElkader.API.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public ProductController(IServiceManager serviceManager )
        {
            _serviceManager = serviceManager;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProduct()
        {

                var products = await _serviceManager.productService().GetAllProducts();
                return Ok(products);
           
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(Guid id)
        {
          
                var product = await _serviceManager.productService().GetProductById(id);
                return Ok(product);
         
            
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPost]
        public async Task<ActionResult> CreateProduct([FromForm]CreateProductDto createProductDto)
        {

                await _serviceManager.productService().AddProduct(createProductDto);
                return Created();
          


        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(Guid id)
        {
            
                await _serviceManager.productService().DeleteProduct(id);
                return NoContent();
           
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPut]
        public async Task<ActionResult> UpdateProduct([FromForm]UpdateProduct updateProduct)
        {
           
                await _serviceManager.productService().UpdateProduct(updateProduct);
                return NoContent();
         
        }
    }
}
