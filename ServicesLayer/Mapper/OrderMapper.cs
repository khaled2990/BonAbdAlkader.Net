using AutoMapper;
using DomainLayer.Dto.Orders;
using DomainLayer.Entity;
using ServicesLayer.Dto.Delivery;
using ServicesLayer.Dto.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Mapper
{
    public class OrderMapper:Profile
    {
        public OrderMapper()
        {
            CreateMap<Order, OrderDto>().
               ForMember(dist => dist.Name, option => option.MapFrom(src => src.GuestName)).
               ForMember(dist => dist.DeliveryPrice, option => option.MapFrom(src => src.DeliveryMethod.Price)).
               ForMember(dist => dist.AreaSpace, option => option.MapFrom(src => src.DeliveryMethod.AreaSpace)).
               ForMember(dist => dist.OrderStatus, option => option.MapFrom(src => src.OrderStatus.ToString())).
               ForMember(dist => dist.orderItemDtos, option => option.MapFrom(src => src.OrderItems)).ReverseMap();

            CreateMap<OrderItem,OrderItemDto>()
                
                .ReverseMap();


            CreateMap<Order, CreateOrder>().
                ForMember(dist => dist.DeliveryId, option => option.MapFrom(src => src.DeliveryMethodId)).
                ForMember(dist => dist.Description, option => option.MapFrom(src => src.ProductDescription)).
                ForMember(dist => dist.DeliveryPrice, option => option.MapFrom(src => src.DeliveryMethod.Price));

            CreateMap<DeliveryMethod, DeliveryDto>().ReverseMap();

            CreateMap<CreateDelivery, DeliveryMethod>().ReverseMap();

        }
    }
}
