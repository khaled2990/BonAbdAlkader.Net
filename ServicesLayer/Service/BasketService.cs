using ServicesLayer.Abstraction;
using DomainLayer.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServicesLayer.Dto.Basket;
using DomainLayer.Entity;
using AutoMapper;
using DomainLayer.ExceptionHandel;

namespace ServicesLayer.Service
{
    internal class BasketService:IBasketService
    {
        private readonly IBasketReoository _basketReoository;
        private readonly IMapper _mapper;

        public BasketService(IBasketReoository basketReoository , IMapper mapper)
        {
           _basketReoository = basketReoository; 
            _mapper = mapper;
        }
        public async Task<BasketDto?> GetBasketByUserId(string? userId)
        {
            if (userId is null) throw new UserNotFoundException();
            var basket=await _basketReoository.GetBasketByUserId(userId);
            if (basket is null) throw new BasketNotFoundEception(userId);
            //List<BasketItemDto> basketItemDtos = [];
            //foreach (var item in basket.basketItem)
            //{
            //    basketItemDtos.Add(new BasketItemDto
            //    {
            //        ProuctId=item.ProuctId,
            //        ProductName=item.ProductName,
            //        ProductDescription=item.ProductDescription,
            //        Price=item.Price,
            //        CoffeeVariant=item.CoffeeVariant,
            //        CoffeeWeight=item.CoffeeWeight,
            //        Quantity=item.Quantity
            //    });
            //}
            //var basketDto = new BasketDto
            //{
            //    basketItemDtos = basketItemDtos
            //};
            //return basketDto;
            return _mapper.Map<BasketDto?>(basket);
        }

        public async Task SetBasket(BasketDto basketDto, string? userId)
        {
            if (userId is null) throw new UserNotFoundException();

            //List<BasketItem> basketItem = [];
            //foreach (var item in basketDto.basketItemDtos)
            //{
            //    basketItem.Add(new BasketItem
            //    {
            //        ProuctId = item.ProuctId,
            //        ProductName = item.ProductName,
            //        ProductDescription = item.ProductDescription,
            //        Price = item.Price,
            //        CoffeeVariant = item.CoffeeVariant,
            //        CoffeeWeight = item.CoffeeWeight,
            //        Quantity = item.Quantity
            //    });
            //}
            //var basket = new Basket
            //{
            //    basketItem= basketItem
            //};
            var basket =_mapper.Map<Basket>(basketDto);
            await _basketReoository.SetBasket(basket, userId);
        }

        public async Task DeleteBasket(string? userId)
        {
            if (userId is null) throw new UserNotFoundException();
            await _basketReoository.DeleteBasket(userId);
        }

    }
}
