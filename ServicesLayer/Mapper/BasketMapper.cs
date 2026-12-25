using AutoMapper;
using DomainLayer.Entity;
using ServicesLayer.Dto.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Mapper
{
    public class BasketMapper:Profile
    {
        public BasketMapper()
        {
            CreateMap<Basket,BasketDto>().
                ForMember(dist=>dist.basketItemDtos,option=>option.MapFrom(src=>src.basketItem)).ReverseMap();
            CreateMap<BasketItem,BasketItemDto>().ReverseMap();
        
        }
    }
}
