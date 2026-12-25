using AutoMapper;
using DomainLayer.Entity;
using ServicesLayer.Dto.Bean;
using ServicesLayer.Dto.Category;
using ServicesLayer.Dto.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Mapper
{
    public class ProductMapper:Profile
    {
        public ProductMapper()
        {
            CreateMap<Product, ProductDto>().
                ForMember(dist => dist.Beans, option => option.MapFrom(src => src.ProductTypes.Select(x=>x.BeanTypeId)))
                .ForMember(dist=>dist.Category,option=>option.MapFrom(src=>src.Category.Name))
                .ReverseMap();

        

   

            CreateMap<BeanType, BeanDto>().ReverseMap();
            CreateMap<BeanType,CreateBean>().ReverseMap();

            CreateMap<Category,CategoryDto>().ReverseMap();
            CreateMap<Category,CreateCategory>().ReverseMap();
        }
    }
}
