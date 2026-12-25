using ServicesLayer.Dto.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Abstraction
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategories();
        Task<CategoryDto> GetCategoryById(Guid id);
        Task AddCategory(CreateCategory createCategory);
        Task UpdateCategory(CategoryDto updateCategory);
        Task DeleteCategory(Guid id);
    }
}
