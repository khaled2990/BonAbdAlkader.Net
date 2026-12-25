using ServicesLayer.Dto.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Abstraction
{
    public interface IBasketService
    {
        Task<BasketDto?> GetBasketByUserId(string userId);
        Task SetBasket(BasketDto basket, string userId);
        Task DeleteBasket(string userId);
    }
}
