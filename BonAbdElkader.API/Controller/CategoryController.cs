using ServicesLayer.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Dto.Category;

namespace BinAbdElkader.API.Controller
{

    [ApiController]
    [Route("api/[Controller]")]
    public class CategoryController:ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public CategoryController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAllCategories()
        {
            var caterories=await _serviceManager.categoryService().GetAllCategories();
            return Ok(caterories);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategoryById(Guid id)
        {
          
                var caterories = await _serviceManager.categoryService().GetCategoryById(id);
                return Ok(caterories);
           
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCategory(Guid id)
        {
           
                await _serviceManager.categoryService().DeleteCategory(id);
                return NoContent();
           
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPost]
        public async Task<ActionResult> AddCategory(CreateCategory createCategory)
        {
           
                await _serviceManager.categoryService().AddCategory(createCategory);
                return Created();
           
        }
        [Authorize(Roles = "admin,superadmin")]
        [HttpPatch]
        public async Task<ActionResult> UpdateCategory(CategoryDto categoryDto)
        {
          
                await _serviceManager.categoryService().UpdateCategory(categoryDto);
                return NoContent();
           
        }
        
    }
}
