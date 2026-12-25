using ServicesLayer.Abstraction;
using DomainLayer.Contract;
using DomainLayer.Entity;
using ServicesLayer.Service.Specifications;
using ServicesLayer.Dto.Category;
using AutoMapper;
using DomainLayer.ExceptionHandel;

namespace ServicesLayer.Service
{
    internal class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<CategoryDto>> GetAllCategories()
        {
            var categorySpecification = new CategorySpecification();
            var category = await _unitOfWork.GetRepository<Category>().GetAll(categorySpecification);
            //List<CategoryDto> categoryDto = [];
            //foreach (var item in category)
            //{
            //    categoryDto.Add(new CategoryDto {Id=item.Id, Name = item.Name });
            //}
            //return categoryDto;
            return _mapper.Map<IEnumerable<CategoryDto>>(category);
        }

        public async Task<CategoryDto> GetCategoryById(Guid id)
        {
            var categorySpecification = new CategorySpecification(id);

            var category = await _unitOfWork.GetRepository<Category>().GetById(categorySpecification);
            if (category is null) throw new CategoryNotFoundEception(id);
            //return new CategoryDto {Id=category.Id, Name = category.Name };
            return _mapper.Map<CategoryDto>(category);
        }
        public async Task AddCategory(CreateCategory createCategory)
        {
            //await _categoryRepository.Add(new Category { Name= createCategory.Name});
            await _unitOfWork.GetRepository<Category>().Add(_mapper.Map<Category>(createCategory));
            await _unitOfWork.GetRepository<Category>().SaveChangesAsync();
        }

        public async Task DeleteCategory(Guid id)
        {
            var categorySpecification = new CategorySpecification(id);

            var category = await _unitOfWork.GetRepository<Category>().GetById(categorySpecification);
            if (category is null) throw new CategoryNotFoundEception(id);
            _unitOfWork.GetRepository<Category>().Delete(category);
            await _unitOfWork.GetRepository<Category>().SaveChangesAsync();
        }


        public async Task UpdateCategory(CategoryDto updateCategory)
        {
            var categorySpecification = new CategorySpecification(updateCategory.Id);

            var category = await _unitOfWork.GetRepository<Category>().GetById(categorySpecification);
            if (category is null) throw new CategoryNotFoundEception(updateCategory.Id);
            category.Name = updateCategory.Name;
            await _unitOfWork.GetRepository<Category>().SaveChangesAsync();
        }
    }
}
