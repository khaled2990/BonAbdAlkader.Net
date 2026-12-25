using ServicesLayer.Abstraction;
using DomainLayer.Contract;
using DomainLayer.Entity;
using ServicesLayer.Service.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServicesLayer.Dto.Products;
using AutoMapper;
using DomainLayer.ExceptionHandel;

namespace ServicesLayer.Service
{
    internal class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISupabaseStorageService _supabaseStorage;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork,
                             ISupabaseStorageService supabaseStorage ,
                             IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _supabaseStorage = supabaseStorage;
            _mapper = mapper;
        }

        public async Task AddProduct(CreateProductDto createProductDto)
        {
            var pictureUrl = await _supabaseStorage
               .UploadImageAsync(createProductDto.PictureUrl);
            var specification = new CategorySpecification(createProductDto.CategoryId);
            var category =await _unitOfWork.GetRepository<Category>().GetById(specification);
            if(category is null)
            {
                throw new CategoryNotFoundEception(createProductDto.CategoryId);
            }
          
            List<ProductType> productTypes = [];
            foreach (var item in createProductDto.BeanTypeId)
            {
                productTypes.Add(new ProductType
                {
                    BeanTypeId=item
                });
            }
            var product = new Product
            {
                Name = createProductDto.Name,
                PictureUrl = pictureUrl,
                Price = createProductDto.Price,
                SpicedPrice = createProductDto.SpicedPrice,
                IsValid = createProductDto.IsValid,
                Category=category,
                ProductTypes=productTypes
            };
            await _unitOfWork.GetRepository<Product>().Add(product);

            await _unitOfWork.GetRepository<Product>().SaveChangesAsync();

        }

        public async Task DeleteProduct(Guid id)
        {
            var productSpecification=new ProductSpecification(id);
            var product =await _unitOfWork.GetRepository<Product>().GetById(productSpecification);
            if (product is null) throw new ProductNotFoundException(id);
            await _supabaseStorage.DeleteImageAsync(product.PictureUrl);
            _unitOfWork.GetRepository<Product>().Delete(product);
            await _unitOfWork.GetRepository<Product>().SaveChangesAsync();

        }

        public async Task<IEnumerable<ProductDto>> GetAllProducts()
        {
            var productSpecification = new ProductSpecification();

            var products =await _unitOfWork.GetRepository<Product>().GetAll(productSpecification);
            var productsDto=_mapper.Map<IEnumerable<ProductDto>>(products);
            return productsDto;
        }

        public async Task<ProductDto?> GetProductById(Guid id)
        {
            var productSpecification = new ProductSpecification(id);

            var product =await _unitOfWork.GetRepository<Product>().GetById(productSpecification);
            if (product is null) throw new ProductNotFoundException(id);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task UpdateProduct(UpdateProduct updateProductDto)
        {
            var productSpecification=new ProductSpecification(updateProductDto.Id);

            var product =await _unitOfWork.GetRepository<Product>().GetById(productSpecification);
            if (product is null)
                 throw new ProductNotFoundException(updateProductDto.Id);
            var categorySpecification=new CategorySpecification(updateProductDto.CategoryId);
            var category=await _unitOfWork.GetRepository<Category>().GetById(categorySpecification);
            if (category is null)
                throw new CategoryNotFoundEception(updateProductDto.CategoryId);
            var PictureUrlDelete = product.PictureUrl;
          var pictureUrl=await _supabaseStorage.UploadImageAsync(updateProductDto.PictureUrl);
            product.Name = updateProductDto.Name;
            product.PictureUrl = pictureUrl;
            product.Price = updateProductDto.Price;
            product.SpicedPrice = updateProductDto.SpicedPrice;
            product.Category=category;
            product.IsValid = updateProductDto.IsValid;
            product.ProductTypes.Clear();
            foreach (var item in updateProductDto.BeanTypeId)
            {
                product.ProductTypes.Add(new ProductType { BeanTypeId = item });
            }
           await _unitOfWork.GetRepository<Product>().SaveChangesAsync();
           await _supabaseStorage.DeleteImageAsync(PictureUrlDelete);

        }
    }
}
